import type { FileDto } from '@sikkhamontri/api-client';
import { ApiError, call, files } from './http';

/**
 * File Service upload flow (docs/system-architecture.md): ask for a slot, PUT the bytes straight to storage,
 * complete, then wait until processing is done. Returns the ready file; the caller sends its id to the main API.
 */
export async function uploadFile(uri: string, purpose: string, fallbackType = 'image/jpeg', fileName = 'upload'): Promise<FileDto> {
  const blob = await (await fetch(uri)).blob();
  const contentType = blob.type || fallbackType;

  const slot = await call(files.POST('/v1/uploads', { body: { purpose, fileName, contentType, sizeBytes: blob.size } }));

  const put = await fetch(slot.uploadUrl, { method: 'PUT', headers: { 'Content-Type': contentType }, body: blob });
  if (!put.ok) throw new ApiError(put.status, 'upload_failed');

  let file = await call(files.POST('/v1/uploads/{fileId}/complete', { params: { path: { fileId: slot.fileId } } }));
  for (let i = 0; i < 20 && (file.status === 'processing' || file.status === 'pending'); i++) {
    await new Promise((r) => setTimeout(r, 600));
    file = await call(files.GET('/v1/files/{fileId}', { params: { path: { fileId: slot.fileId } } }));
  }
  if (file.status !== 'ready') throw new ApiError(422, file.status === 'rejected' ? 'file_rejected' : 'file_not_ready');
  return file;
}
