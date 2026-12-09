// Typed clients for the main API and the File Service, generated from their OpenAPI specs.
import createClient, { type Middleware } from 'openapi-fetch';
import type { components as ApiComponents, paths as ApiPaths } from './generated/api';
import type { components as FilesComponents, paths as FilesPaths } from './generated/files';

export type { ApiPaths, FilesPaths };
export type ApiSchemas = ApiComponents['schemas'];
export type FilesSchemas = FilesComponents['schemas'];

// Handy aliases used by the apps
export type AuthResponse = NonNullable<ApiSchemas['AuthResponse']>;
export type TokenPairResponse = NonNullable<ApiSchemas['TokenPairResponse']>;
export type SendOtpResponse = NonNullable<ApiSchemas['SendOtpResponse']>;
export type MeDto = NonNullable<ApiSchemas['MeDto']>;
export type SettingsDto = NonNullable<ApiSchemas['SettingsDto']>;
export type LevelsResponse = NonNullable<ApiSchemas['LevelsResponse']>;
export type LevelDto = NonNullable<ApiSchemas['LevelDto']>;
export type GroupDto = NonNullable<ApiSchemas['GroupDto']>;
export type BatchDto = NonNullable<ApiSchemas['BatchDto']>;
export type SubjectsResponse = NonNullable<ApiSchemas['SubjectsResponse']>;
export type SubjectDto = NonNullable<ApiSchemas['SubjectDto']>;
export type SubjectTreeResponse = NonNullable<ApiSchemas['SubjectTreeResponse']>;
export type PaperNode = NonNullable<ApiSchemas['PaperNode']>;
export type ChapterNode = NonNullable<ApiSchemas['ChapterNode']>;
export type TopicNode = NonNullable<ApiSchemas['TopicNode']>;
export type StandardDto = NonNullable<ApiSchemas['StandardDto']>;
export type InstitutionDto = NonNullable<ApiSchemas['InstitutionDto']>;
export type QuestionDto = NonNullable<ApiSchemas['QuestionDto']>;
export type OptionDto = NonNullable<ApiSchemas['OptionDto']>;
export type CqPartDto = NonNullable<ApiSchemas['CqPartDto']>;
export type PaperSummaryDto = NonNullable<ApiSchemas['PaperSummaryDto']>;
export type PaperDetailDto = NonNullable<ApiSchemas['PaperDetailDto']>;
export type ExplanationStateDto = NonNullable<ApiSchemas['ExplanationStateDto']>;
export type ExplanationDto = NonNullable<ApiSchemas['ExplanationDto']>;
export type UnlockExplanationRequest = NonNullable<ApiSchemas['UnlockExplanationRequest']>;
export type FileDto = NonNullable<FilesSchemas['FileDto']>;
export type CreateUploadResponse = NonNullable<FilesSchemas['CreateUploadResponse']>;

/** RFC 7807 problem body with the stable `code` the apps switch on (docs/backend-api.md, error table). */
export interface Problem {
  type?: string;
  status: number;
  code: string;
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
  attemptsLeft?: number;
  retryAfter?: number;
  resetAt?: string;
  limit?: string;
  [key: string]: unknown;
}

export interface ClientOptions {
  /** Custom fetch, e.g. one that adds the access token and refreshes it. */
  fetch?: (input: Request) => Promise<Response>;
}

export function createApiClient(baseUrl: string, options: ClientOptions = {}) {
  return createClient<ApiPaths>({ baseUrl, fetch: options.fetch });
}

export function createFilesClient(baseUrl: string, options: ClientOptions = {}) {
  return createClient<FilesPaths>({ baseUrl, fetch: options.fetch });
}

export type { Middleware };
