import { Button } from "../components/ui/Button";
import { Card } from "../components/ui/Card";
import { useAlerts, useMarkAlertRead } from "../hooks/usePortalData";

export function AlertsPage() {
  const alerts = useAlerts();
  const markRead = useMarkAlertRead();

  return (
    <Card title="In-App Alert Inbox" subtitle="Severity-triggered matches for your stack">
      <ul className="space-y-3">
        {alerts.data?.length === 0 ? <li className="text-sm text-slate-400">No alerts.</li> : null}
        {alerts.data?.map((alert) => (
          <li key={alert.id} className="rounded-md border border-slate-700 p-3">
            <div className="flex items-center justify-between">
              <p className="font-medium">{alert.message}</p>
              <Button
                variant={alert.isRead ? "secondary" : "primary"}
                onClick={() => markRead.mutate({ id: alert.id, isRead: !alert.isRead })}
              >
                {alert.isRead ? "Mark Unread" : "Mark Read"}
              </Button>
            </div>
            <p className="text-xs text-slate-400">
              Severity: {alert.severity ?? "N/A"} | Created: {new Date(alert.createdAtUtc).toLocaleString()}
            </p>
          </li>
        ))}
      </ul>
    </Card>
  );
}
