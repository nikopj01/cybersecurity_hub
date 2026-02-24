export function PasswordRules({ password }: { password: string }) {
  const rules = [
    { label: "At least 8 characters", ok: password.length >= 8 },
    { label: "Contains uppercase letter", ok: /[A-Z]/.test(password) },
    { label: "Contains lowercase letter", ok: /[a-z]/.test(password) },
    { label: "Contains number", ok: /[0-9]/.test(password) },
    { label: "Contains special character", ok: /[^a-zA-Z0-9]/.test(password) },
  ];

  return (
    <ul className="space-y-1 rounded-md border border-cyan-900/60 bg-slate-950/60 p-3 text-xs">
      {rules.map((rule) => (
        <li key={rule.label} className={rule.ok ? "text-emerald-300" : "text-slate-400"}>
          {rule.ok ? "OK" : "-"} {rule.label}
        </li>
      ))}
    </ul>
  );
}
