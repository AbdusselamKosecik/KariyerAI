/**
 * Convert a MinIO path (e.g. "logos/xxx.png") to a public file URL.
 * Returns empty string if path is null/empty.
 */
export function fileUrl(path?: string | null): string {
  if (!path) return '';
  // Already absolute URL
  if (path.startsWith('http')) return path;
  // Convert to public files endpoint
  return `/api/public/files/${path}`;
}
