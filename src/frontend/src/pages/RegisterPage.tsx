import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { Button } from "../components/ui/Button";
import { useAuth } from "../hooks/useAuth";
import { PasswordRules } from "../components/ui/PasswordRules";

export function RegisterPage() {
  const { register } = useAuth();
  const navigate = useNavigate();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [rememberMe, setRememberMe] = useState(true);
  const [error, setError] = useState<string | null>(null);

  return (
    <main className="flex min-h-screen items-center justify-center bg-[radial-gradient(circle_at_75%_0%,#dcf97f40_0%,transparent_45%),radial-gradient(circle_at_15%_0%,#7dd3fc2b_0%,transparent_35%),linear-gradient(180deg,#06080d_0%,#020409_65%,#020409_100%)] p-6">
      <form
        className="w-full max-w-md space-y-4 rounded-xl border border-zinc-700 bg-zinc-900/80 p-6 shadow-[0_0_40px_rgba(132,204,22,0.08)]"
        onSubmit={async (event) => {
          event.preventDefault();
          setError(null);
          try {
            await register(email, password, rememberMe);
            navigate("/dashboard");
          } catch {
            setError("Registration failed. Ensure password meets policy.");
          }
        }}
      >
        <p className="text-xs uppercase tracking-[0.2em] text-zinc-400">Threat Operations</p>
        <h1 className="text-2xl font-semibold text-zinc-100">Create account</h1>
        <input
          className="w-full rounded-md border border-zinc-700 bg-zinc-950 px-3 py-2 text-zinc-100"
          placeholder="Email"
          type="email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
        />
        <input
          className="w-full rounded-md border border-zinc-700 bg-zinc-950 px-3 py-2 text-zinc-100"
          placeholder="Password"
          type="password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
        />
        <PasswordRules password={password} />
        <label className="flex items-center gap-2 text-sm text-zinc-300">
          <input
            type="checkbox"
            checked={rememberMe}
            onChange={(e) => setRememberMe(e.target.checked)}
          />
          Remember me
        </label>
        {error ? <p className="text-sm text-rose-400">{error}</p> : null}
        <Button className="w-full !bg-lime-300 !text-zinc-950 hover:!bg-lime-200" type="submit">
          Register
        </Button>
        <p className="text-sm text-zinc-400">
          Already registered?{" "}
          <Link to="/login" className="text-lime-300 hover:text-lime-200">
            Sign in
          </Link>
        </p>
        <p className="text-xs text-zinc-500">
          Read more about the platform on{" "}
          <Link to="/" className="text-zinc-300 hover:text-zinc-100">
            landing page
          </Link>
        </p>
      </form>
    </main>
  );
}
