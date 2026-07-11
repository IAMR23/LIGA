import { useQuery } from '@tanstack/react-query';
import { RefreshCw } from 'lucide-react';
import { httpClient } from '../api/httpClient';

interface ModulePageProps {
  title: string;
  module: string;
}

export function ModulePage({ title, module }: ModulePageProps) {
  const query = useQuery({
    queryKey: ['module', module],
    queryFn: async () => {
      const { data } = await httpClient.get(`/${module}`);
      return Array.isArray(data) ? data : [data];
    },
  });

  return (
    <section className="page-stack">
      <div className="page-heading">
        <div>
          <span className="eyebrow">Modulo</span>
          <h1>{title}</h1>
        </div>
        <button className="secondary-button" type="button" onClick={() => query.refetch()}>
          <RefreshCw size={16} />
          Actualizar
        </button>
      </div>

      <section className="work-panel">
        <div className="table-shell">
          <table>
            <thead>
              <tr>
                <th>Estado</th>
                <th>Registros</th>
                <th>Endpoint</th>
              </tr>
            </thead>
            <tbody>
              <tr>
                <td>{query.isLoading ? 'Cargando' : query.isError ? 'Error' : 'Disponible'}</td>
                <td>{query.data?.length ?? 0}</td>
                <td>/api/{module}</td>
              </tr>
            </tbody>
          </table>
        </div>
      </section>
    </section>
  );
}

