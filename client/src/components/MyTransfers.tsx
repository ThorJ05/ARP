import type { MyTransferResponse } from "../api/api";
import { formatDate } from "../utils/dates";
import { accountLabel, hours, statusLabel } from "../utils/format";

export function MyTransfers({ transfers }: { transfers: MyTransferResponse[] }) {
  if (transfers.length === 0) return <p className="muted">No transfer requests yet.</p>;

  return (
    <table>
      <thead>
        <tr>
          <th>Balance</th>
          <th>Period from</th>
          <th className="number">Hours</th>
          <th>Status</th>
          <th>Decision</th>
        </tr>
      </thead>
      <tbody>
        {transfers.map((t) => (
          <tr key={t.id}>
            <td>{accountLabel(t.account)}</td>
            <td>{formatDate(t.fromPeriodStart)}</td>
            <td className="number">{hours(t.hours)}</td>
            <td>{statusLabel(t.status)}</td>
            <td>{t.decisionReason}</td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
