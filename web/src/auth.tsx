import { createContext, useContext, useEffect, useState } from 'react';
import { setTokenGetter } from './lib/api';
import { api } from './lib/api';
import type { AuthResponse } from './types';

export type AuthState = { user: { id: string; email: string; fullName: string } | null; token: string | null };
const Ctx = createContext<{ auth: AuthState; signIn: (email: string, password: string) => Promise<void>; signOut: () => void }>({} as any);

export function AuthProvider({ children }: { children: React.ReactNode }) {
    const [auth, setAuth] = useState<AuthState>(() => {
        const raw = localStorage.getItem('auth');
        return raw ? JSON.parse(raw) : { user: null, token: null };
    });
    useEffect(() => { localStorage.setItem('auth', JSON.stringify(auth)); }, [auth]);
    useEffect(() => { setTokenGetter(() => auth.token); }, [auth.token]);

    async function signIn(email: string, password: string) {
        const res = await api<AuthResponse>('/api/auth/login', { method: 'POST', json: { email, password } });
        setAuth({ user: res.user, token: res.accessToken });
    }
    function signOut() { setAuth({ user: null, token: null }); }

    return <Ctx.Provider value={{ auth, signIn, signOut }}>{children}</Ctx.Provider>;
}
export const useAuth = () => useContext(Ctx);