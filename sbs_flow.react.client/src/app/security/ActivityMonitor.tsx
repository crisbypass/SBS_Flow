import { useCallback, useEffect, useRef, useState } from 'react';
import { Hourglass } from 'lucide-react';

import { Button } from '../../components/ui/Button/Button';

import './ActivityMonitor.css';

interface ActivityMonitorProps {
    isAuthenticated: boolean;
    sessionRenewalAt: Date | null;
    sessionExpiresAt: Date | null;
    renewSession: () => Promise<boolean>;
    logout: () => Promise<void>;
}

type ActivityPhase =
    | 'idle'
    | 'waiting'
    | 'prompting'
    | 'renewing'
    | 'logging-out';

interface PromptState {
    sessionExpiresAt: number;
}

export function ActivityMonitor({
    isAuthenticated,
    sessionRenewalAt,
    sessionExpiresAt,
    renewSession,
    logout,
}: ActivityMonitorProps) {
    const [prompt, setPrompt] = useState<PromptState | null>(null);
    const [countdownTick, setCountdownTick] = useState(() => Date.now());
    const [isRenewing, setIsRenewing] = useState(false);
    const [isLoggingOut, setIsLoggingOut] = useState(false);

    const phaseRef = useRef<ActivityPhase>('idle');

    const toleranceTimerRef = useRef<number | null>(null);
    const countdownTimerRef = useRef<number | null>(null);

    const clearTimer = useCallback(
        (timerRef: { current: number | null }) => {
            if (timerRef.current !== null) {
                window.clearTimeout(timerRef.current);
                timerRef.current = null;
            }
        },
        [],
    );

    const stopMonitoring = useCallback(() => {
        clearTimer(toleranceTimerRef);
        clearTimer(countdownTimerRef);
    }, [clearTimer]);

    const forceLogout = useCallback(async () => {
        if (
            phaseRef.current === 'logging-out' ||
            phaseRef.current === 'idle'
        ) {
            return;
        }

        phaseRef.current = 'logging-out';
        setIsLoggingOut(true);

        stopMonitoring();
        setPrompt(null);

        try {
            await logout();
        } finally {
            phaseRef.current = 'idle';
            setIsLoggingOut(false);
        }
    }, [logout, stopMonitoring]);

    const handleRenewSession = useCallback(async () => {
        if (phaseRef.current !== 'prompting') {
            return;
        }

        phaseRef.current = 'renewing';
        setIsRenewing(true);

        try {
            const renewed = await renewSession();

            if (renewed) {
                phaseRef.current = 'waiting';
                return;
            }
        } catch {
            // A falha mantém o prompt até a expiração da sessão.
        } finally {
            setIsRenewing(false);
        }

        phaseRef.current = 'prompting';
        setCountdownTick(Date.now());
    }, [renewSession]);

    // Agenda o prompt para o início da janela de tolerância.
    useEffect(() => {
        stopMonitoring();

        phaseRef.current = 'idle';

        if (
            !isAuthenticated ||
            !sessionRenewalAt ||
            !sessionExpiresAt
        ) {
            return;
        }

        const renewalAt = sessionRenewalAt.getTime();
        const expiresAt = sessionExpiresAt.getTime();

        if (
            !Number.isFinite(renewalAt) ||
            !Number.isFinite(expiresAt) ||
            expiresAt <= renewalAt ||
            expiresAt <= Date.now()
        ) {
            return;
        }

        phaseRef.current = 'waiting';

        const delayUntilPrompt = Math.max(
            0,
            renewalAt - Date.now(),
        );

        toleranceTimerRef.current = window.setTimeout(() => {
            if (phaseRef.current !== 'waiting') {
                return;
            }

            phaseRef.current = 'prompting';

            setPrompt({
                sessionExpiresAt: expiresAt,
            });

            setCountdownTick(Date.now());
        }, delayUntilPrompt);

        return () => {
            stopMonitoring();
            phaseRef.current = 'idle';
        };
    }, [
        isAuthenticated,
        sessionRenewalAt,
        sessionExpiresAt,
        stopMonitoring,
    ]);

    // O prompt só é válido para a sessão à qual pertence.
    const currentSessionExpiry = sessionExpiresAt?.getTime();

    const activePrompt =
        isAuthenticated &&
            prompt !== null &&
            prompt.sessionExpiresAt === currentSessionExpiry
            ? prompt
            : null;

    // A contagem regressiva usa o vencimento real da sessão.
    const remainingMs = activePrompt
        ? Math.max(
            0,
            activePrompt.sessionExpiresAt - countdownTick,
        )
        : 0;

    const remainingSeconds = Math.ceil(remainingMs / 1000);

    // Atualiza a contagem e encerra a sessão quando ela expirar.
    useEffect(() => {
        if (!activePrompt) {
            return;
        }

        const remaining = activePrompt.sessionExpiresAt - Date.now();

        if (remaining <= 0) {
            void forceLogout();
            return;
        }

        countdownTimerRef.current = window.setTimeout(() => {
            setCountdownTick(Date.now());
        }, Math.min(1000, remaining));

        return () => clearTimer(countdownTimerRef);
    }, [
        activePrompt,
        countdownTick,
        forceLogout,
        clearTimer,
    ]);

    // Limpeza final ao desmontar o componente.
    useEffect(() => {
        return stopMonitoring;
    }, [stopMonitoring]);

    if (!activePrompt) {
        return null;
    }

    return (
        <div className="activity-monitor-overlay">
            <div
                className="activity-monitor-dialog"
                role="alertdialog"
                aria-modal="true"
                aria-labelledby="activity-monitor-title"
                aria-describedby="activity-monitor-message"
            >
                <div
                    className="activity-monitor-icon"
                    aria-hidden="true"
                >
                    <Hourglass size={28} />
                </div>

                <h2
                    id="activity-monitor-title"
                    className="activity-monitor-title"
                >
                    Você ainda está aí?
                </h2>

                <p
                    id="activity-monitor-message"
                    className="activity-monitor-message"
                >
                    Sua sessão está prestes a expirar
                    por inatividade.
                </p>

                <div className="activity-monitor-countdown">
                    <span
                        className="activity-monitor-countdown-value"
                        aria-live="off"
                    >
                        {remainingSeconds}
                    </span>

                    <span className="activity-monitor-countdown-label">
                        segundos restantes
                    </span>
                </div>

                <div className="activity-monitor-actions">
                    <Button
                        variant="primary"
                        onClick={() => void handleRenewSession()}
                        disabled={isRenewing || isLoggingOut}
                    >
                        {isRenewing ? 'Renovando...' : 'Continuar conectado'}
                    </Button>

                    <Button
                        variant="secondary"
                        onClick={() => void forceLogout()}
                        disabled={isRenewing || isLoggingOut}
                    >
                        {isLoggingOut ? 'Saindo...' : 'Sair'}
                    </Button>
                </div>
            </div>
        </div>
    );
}