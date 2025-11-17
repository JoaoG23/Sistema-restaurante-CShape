import { AUTH_TOKEN_STORAGE_KEY } from "../../config/authConfig";

export type HttpMethod = "GET" | "POST" | "PUT" | "PATCH" | "DELETE";

export type RequestOptions<TBody> = {
  method?: HttpMethod;
  path: string;
  body?: TBody;
  signal?: AbortSignal;
};

export type HttpClientConfig = {
  baseUrl: string;
};

export class HttpClient {
  private readonly baseUrl: string;

  constructor(config: HttpClientConfig) {
    this.baseUrl = config.baseUrl;
  }

  async request<TResponse, TBody = unknown>(
    options: RequestOptions<TBody>
  ): Promise<TResponse> {
    const { method = "GET", path, body, signal } = options;

    const token = window.localStorage.getItem(AUTH_TOKEN_STORAGE_KEY);

    const headers: HeadersInit = {
      "Content-Type": "application/json",
    };

    if (token) {
      headers.Authorization = `Bearer ${token}`;
    }

    const response = await fetch(`${this.baseUrl}${path}`, {
      method,
      headers,
      body: body ? JSON.stringify(body) : undefined,
      signal,
    });

    if (!response.ok) {
      const errorText = await response.text().catch(() => "");
      throw new Error(errorText || `HTTP error! status: ${response.status}`);
    }

    if (response.status === 204) {
      return {} as TResponse;
    }

    const data = (await response.json()) as TResponse;
    return data;
  }
}

const baseUrl = import.meta.env.VITE_API_BASE_URL ?? "http://localhost:5070";

export const httpClient = new HttpClient({ baseUrl });
