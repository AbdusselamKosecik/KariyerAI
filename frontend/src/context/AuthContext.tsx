import { createContext, useContext, useState, ReactNode } from 'react';

interface AuthUser {
  id: string;
  name: string;
  role: 'company' | 'admin';
  token: string;
}

interface AuthContextType {
  user: AuthUser | null;
  login: (token: string, role: 'company' | 'admin', userData: any) => void;
  logout: () => void;
  isAdmin: boolean;
  isCompany: boolean;
  isAuthenticated: boolean;
}

const AuthContext = createContext<AuthContextType>(null!);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(() => {
    const stored = localStorage.getItem('user');
    return stored ? JSON.parse(stored) : null;
  });

  const login = (token: string, role: 'company' | 'admin', userData: any) => {
    const u: AuthUser = {
      id: userData.id,
      name: userData.companyName || userData.fullName || userData.name,
      role,
      token,
    };
    localStorage.setItem('token', token);
    localStorage.setItem('user', JSON.stringify(u));
    setUser(u);
  };

  const logout = () => {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    setUser(null);
  };

  return (
    <AuthContext.Provider
      value={{
        user,
        login,
        logout,
        isAdmin: user?.role === 'admin',
        isCompany: user?.role === 'company',
        isAuthenticated: !!user,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export const useAuth = () => useContext(AuthContext);
