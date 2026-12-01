import { RouterProvider } from 'react-router-dom';

import { router } from './core/routing/router';

import './App.css';

const App = () => {
    return <RouterProvider router={router} />;
};

export default App;