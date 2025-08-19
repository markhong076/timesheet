// web/src/pages/SignUpPage.tsx
import { useForm } from "react-hook-form";
import { z } from "zod";
import { zodResolver } from "@hookform/resolvers/zod";
import { useNavigate } from "react-router-dom";
import { useCreateUser } from "../hooks/useApi";
import { useAuth } from "../auth";

const Schema = z.object({
  fullName: z.string().min(1, "Full name is required"),
  email: z.string().email("Enter a valid email"),
  password: z.string().min(6, "Min 6 characters"),
});
type FormData = z.infer<typeof Schema>;

export default function SignUpPage() {
  const nav = useNavigate();
  const { signIn } = useAuth();
  const createUser = useCreateUser();

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<FormData>({ resolver: zodResolver(Schema) });

  const onSubmit = async (data: FormData) => {
    try {
      // 1) create account
      await createUser.mutateAsync({
        email: data.email,
        password: data.password,
        fullName: data.fullName,
      });

      // 2) sign in with same creds
      await signIn(data.email, data.password);

      // 3) go to list (your timesheets)
      nav("/");
    } catch (err) {
      // error surfaced below from createUser.error or via thrown signIn
      console.error(err);
    }
  };

  return (
    <div className="max-w-md mx-auto p-4 space-y-3">
      <h1 className="text-2xl font-semibold">Create Account</h1>

      <form onSubmit={handleSubmit(onSubmit)} className="space-y-3">
        <div>
          <input
            className="border p-2 w-full"
            placeholder="Full name"
            {...register("fullName")}
            autoComplete="name"
          />
          {errors.fullName && (
            <p className="text-red-600 text-sm">{errors.fullName.message}</p>
          )}
        </div>

        <div>
          <input
            className="border p-2 w-full"
            placeholder="Email"
            type="email"
            {...register("email")}
            autoComplete="email"
          />
          {errors.email && (
            <p className="text-red-600 text-sm">{errors.email.message}</p>
          )}
        </div>

        <div>
          <input
            className="border p-2 w-full"
            placeholder="Password"
            type="password"
            {...register("password")}
            autoComplete="new-password"
          />
          {errors.password && (
            <p className="text-red-600 text-sm">{errors.password.message}</p>
          )}
        </div>

        <button
          className="bg-black text-white px-4 py-2 rounded disabled:opacity-60"
          type="submit"
          disabled={createUser.isPending}
        >
          {createUser.isPending ? "Creating..." : "Create account"}
        </button>

        {(createUser.isError) && (
          <p className="text-red-600">
            {(createUser.error as Error).message}
          </p>
        )}
      </form>

      <p className="text-sm text-gray-600">
        Already have an account? <a className="underline" href="/signin">Sign in</a>
      </p>
    </div>
  );
}
