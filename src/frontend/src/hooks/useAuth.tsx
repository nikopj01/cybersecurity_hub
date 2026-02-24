/* eslint-disable react-refresh/only-export-components */
import { createContext, useContext, useMemo, useState } from "react";
import { clearAccessToken, getAccessToken, setAccessToken } from "../lib/api";
import { apiClient } from "../lib/api";

type AuthContextValue = {
  isAuthenticated: boolean;
  email: string | null;
  login: (email: string, password: string, rememberMe: boolean) => Promise<void>;
  register: (email: string, password: string, rememberMe: boolean) => Promise<void>;
  logout: () => Promise<void>;
};

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [email, setEmail] = useState<string | null>(null);
  const [isAuthenticated, setIsAuthenticated] = useState<boolean>(Boolean(getAccessToken()));

  const login = async (emailAddress: string, password: string, rememberMe: boolean) => {
    const response = await apiClient.post("/api/auth/login", {
      email: emailAddress,
      password,
      rememberMe,
    });

    setAccessToken(response.data.accessToken);
    setEmail(response.data.email);
    setIsAuthenticated(true);
  };

  const register = async (emailAddress: string, password: string, rememberMe: boolean) => {
    const response = await apiClient.post("/api/auth/register", {
      email: emailAddress,
      password,
      rememberMe,
    });

    setAccessToken(response.data.accessToken);
    setEmail(response.data.email);
    setIsAuthenticated(true);
  };

  const logout = async () => {
    await apiClient.post("/api/auth/logout");
    clearAccessToken();
    setEmail(null);
    setIsAuthenticated(false);
  };

  const value = useMemo(
    () => ({
      isAuthenticated,
      email,
      login,
      register,
      logout,
    }),
    [isAuthenticated, email]
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth must be used within AuthProvider");
  }

  return context;
}
