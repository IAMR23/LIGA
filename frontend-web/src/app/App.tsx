import { useEffect } from 'react';
import { BrowserRouter } from 'react-router-dom';
import { configureAuthInterceptor } from '../shared/api/authInterceptor';
import { AppProviders } from './providers/AppProviders';
import { AppRoutes } from './routes/AppRoutes';

let interceptorConfigured = false;

export function App() {
  useEffect(() => {
    if (!interceptorConfigured) {
      configureAuthInterceptor();
      interceptorConfigured = true;
    }
  }, []);

  return (
    <AppProviders>
      <BrowserRouter>
        <AppRoutes />
      </BrowserRouter>
    </AppProviders>
  );
}

