import type { MyRequestResponse } from "../api/api";
import { formatDate } from "../utils/dates";
import { accountLabel, hours, statusLabel } from "../utils/format";

interface Props {
  requests: MyRequestResponse[];
  onCancel: (request: MyRequestResponse) => void;
}

export function MyRequests({ requests, onCancel }: Props) {
  if (requests.length === 0) return <p className="muted">No holiday requests yet.</p>;

  return (
    <table>
      <thead>
        <tr>
          <th>From</th>
          <th>To</th>
          <th>Balance</th>
          <th className="number">Hours</th>
          <th>Status</th>
          <th>Decision</th>
          <th />
        </tr>
      </thead>
      <tbody>
        {requests.map((r) => (
          <tr key={r.id}>
            <td>{formatDate(r.startDate)}</td>
            <td>{formatDate(r.endDate)}</td>
            <td>{accountLabel(r.account)}</td>
            <td className="number">{hours(r.hours)}</td>
            <td>{statusLabel(r.status)}</td>
            <td>
              {r.decidedAtUtc && <span className="muted">{formatDate(r.decidedAtUtc)} </span>}
              {r.decisionReason}
            </td>
            <td>
              {r.canCancel && (
                <button type="button" onClick={() => onCancel(r)}>
                  {r.status === "Approved" ? "Ask to cancel" : "Withdraw"}
                </button>
              )}
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
