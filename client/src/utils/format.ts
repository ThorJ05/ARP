// Small helpers that show values from the API the same way everywhere in the app.

/** Hours with two decimals, e.g. 7.4 becomes "7.40". Missing hours are shown as "0.00". */
export const hours = (value?: number | null) => (value ?? 0).toFixed(2);

const accountLabels: Record<string, string> = {
  Weeks1To5: "Weeks 1-5",
  Week6: "Week 6",
};

/** The holiday account as the user reads it, e.g. "Weeks1To5" becomes "Weeks 1-5". */
export const accountLabel = (account?: string | null) => accountLabels[account ?? ""] ?? account ?? "";

const statusLabels: Record<string, string> = {
  Pending: "Waiting for approval",
  Approved: "Approved",
  Rejected: "Rejected",
  CancellationRequested: "Cancellation requested",
  Cancelled: "Cancelled",
};

/** The status of a holiday or transfer request as the user reads it, e.g. "Pending" becomes "Waiting for approval". */
export const statusLabel = (status?: string | null) => statusLabels[status ?? ""] ?? status ?? "";
