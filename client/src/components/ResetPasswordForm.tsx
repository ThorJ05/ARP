import { useState } from "react";

interface Props {
  onSave: (password: string) => Promise<void>;
}

/** The system owner gives an employee a new password, e.g. when they have forgotten it. */
export function ResetPasswordForm({ onSave }: Props) {
  const [password, setPassword] = useState("");

  async function save() {
    await onSave(password);
    setPassword("");
  }

  return (
    <div className="form">
      <h3>New password</h3>
      <label>
        New password (at least 12 characters)
        <input
          type="password"
          autoComplete="new-password"
          minLength={12}
          value={password}
          onChange={(e) => setPassword(e.target.value)}
        />
      </label>
      <div className="buttons">
        <button type="button" disabled={password.length < 12} onClick={() => void save()}>
          Set new password
        </button>
      </div>
    </div>
  );
}
