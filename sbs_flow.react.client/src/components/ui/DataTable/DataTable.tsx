
import type { ReactNode } from 'react';
import './DataTable.css';

type DataTableAlignment = 'left' | 'center' | 'right';

export interface DataTableColumn<T> {
    key: string;
    label: string;
    header: ReactNode;
    render: (row: T, index: number) => ReactNode;
    align?: DataTableAlignment;
    width?: string;
    headerColSpan?: number;
    className?: string;
    headerClassName?: string;
    cellClassName?: string;
}

interface DataTableProps<T> {
    data: T[];
    columns: DataTableColumn<T>[];
    getRowKey: (row: T) => string | number;
    emptyState?: ReactNode;
    ariaLabel: string;
    className?: string;
}

export const DataTable = <T,>({
    data,
    columns,
    getRowKey,
    emptyState,
    ariaLabel,
    className = '',
}: DataTableProps<T>) => {
    const tableClasses = [
        'data-table',
        className,
    ].filter(Boolean).join(' ');

    if (data.length === 0 && emptyState) {
        return (
            <div className={tableClasses}>
                {emptyState}
            </div>
        );
    }

    return (
        <div className={tableClasses}>
            <table
                className="data-table__table"
                aria-label={ariaLabel}
            >
                <thead className="data-table__head">
                    <tr>
                        {columns.map((column) => (
                            <th
                                key={column.key}
                                scope="col"
                                colSpan={column.headerColSpan ?? 1}
                                className={[
                                    'data-table__heading',
                                    column.align
                                        ? `data-table__heading--${column.align}`
                                        : '',
                                    column.headerClassName,
                                ].filter(Boolean).join(' ')}
                                style={
                                    column.width
                                        ? { width: column.width }
                                        : undefined
                                }
                            >
                                {column.header}
                            </th>
                        ))}
                    </tr>
                </thead>

                <tbody className="data-table__body">
                    {data.map((row, rowIndex) => (
                        <tr
                            key={getRowKey(row)}
                            className="data-table__row"
                        >
                            {columns.map((column) => (
                                <td
                                    key={column.key}
                                    data-label={column.label}
                                    className={[
                                        'data-table__cell',
                                        column.align
                                            ? `data-table__cell--${column.align}`
                                            : '',
                                        column.className,
                                        column.cellClassName,
                                    ].filter(Boolean).join(' ')}
                                >
                                    {column.render(row, rowIndex)}
                                </td>
                            ))}
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
};
