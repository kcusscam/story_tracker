// Thin, typed wrappers around fetch. You should not need to change this file.

/** Thrown when the API returns a non-2xx response. */
export class ApiError extends Error {
  constructor(
    public readonly status: number,
    message: string,
    /** Field-level errors from a ValidationProblem response, e.g. { "Headline": ["Required"] }. */
    public readonly errors: Record<string, string[]> = {},
  ) {
    super(message);
  }
}

interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

async function handle<T>(response: Response): Promise<T> {
  if (response.ok) {
    if (response.status === 204) return undefined as T;
    return (await response.json()) as T;
  }

  // ASP.NET Core returns ProblemDetails (or ValidationProblemDetails) bodies for errors.
  let message = `${response.status} ${response.statusText}`;
  let errors: Record<string, string[]> = {};
  try {
    const problem = (await response.json()) as ProblemDetails;
    message = problem.detail ?? problem.title ?? message;
    errors = problem.errors ?? {};
  } catch {
    // Body was empty or not JSON; keep the status text.
  }
  throw new ApiError(response.status, message, errors);
}

export async function getJson<T>(url: string): Promise<T> {
  return handle<T>(await fetch(url, { headers: { Accept: "application/json" } }));
}

export async function sendJson<TResponse, TBody = unknown>(
  method: "POST" | "PUT" | "PATCH" | "DELETE",
  url: string,
  body?: TBody,
): Promise<TResponse> {
  return handle<TResponse>(
    await fetch(url, {
      method,
      headers: { "Content-Type": "application/json", Accept: "application/json" },
      body: body === undefined ? undefined : JSON.stringify(body),
    }),
  );
}
