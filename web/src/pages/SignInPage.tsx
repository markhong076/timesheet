import { useForm } from 'react-hook-form';
import { useAuth } from '../auth';
import { useNavigate } from 'react-router-dom';

type Form = { email: string; password: string };
export default function SignInPage() {
    const { register, handleSubmit } = useForm<Form>();
    const { signIn } = useAuth();
    const nav = useNavigate();
    return (
        <div className="max-w-md mx-auto p-4 space-y-3">
        <h1 className="text-2xl font-semibold">Sign in</h1>
            <form onSubmit={handleSubmit(async (d) => { await signIn(d.email, d.password); nav('/'); })} className="space-y-3">
                <input className="border p-2 w-full" placeholder="Email" {...register('email')} />
                <input className="border p-2 w-full" placeholder="Password" type="password" {...register('password')} />
                <button className="bg-black text-white px-4 py-2 rounded">Sign in</button>
            </form>
        </div>
    );
}