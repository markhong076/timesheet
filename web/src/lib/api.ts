export const API_BASE = import.meta.env.VITE_API_BASE || "http://localhost:5183";

type Options = Omit<RequestInit, "headers" | "body"> & {
  headers?: HeadersInit;
  json?: unknown;
  body?: BodyInit | null;
};

let _getToken: () => string | null = () => null;
export function setTokenGetter(fn: () => string | null) { _getToken = fn; }

export async function api<T>(path: string, opts: Options = {}): Promise<T> {
  // Normalize to a real Headers instance so we can set() safely
  const headers = new Headers(opts.headers);
  headers.set("Accept", "application/json");
  const token = _getToken();
  if (token) headers.set("Authorization", `Bearer ${token}`);
  let method = opts.method ?? "GET";

  let body = opts.body ?? null;
  if (opts.json !== undefined) {
    headers.set("Content-Type", "application/json");
    body = JSON.stringify(opts.json);
    if (!opts.method) method = "POST";
  }

  const res = await fetch(API_BASE + path, { ...opts, method, headers, body });

  const text = await res.text();
  let data: any = null;
  try { data = text ? JSON.parse(text) : null; } catch { data = text; }

  if (!res.ok) {
    const msg = typeof data === "string" ? data : data?.detail ?? data?.title ?? res.statusText;
    throw new Error(msg);
  }
  return data as T;
}
