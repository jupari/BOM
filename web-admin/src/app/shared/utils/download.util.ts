import { HttpResponse } from '@angular/common/http';

/**
 * Triggers a browser download from an HttpResponse<Blob> obtained via
 * ApiClientService.getBlob(). Handles three things the old ad-hoc
 * `URL.createObjectURL(blob); link.click();` pattern in reports.page.ts didn't:
 *
 * 1. A server error returned as a JSON body still arrives here as a "blob" (since
 *    the request was made with responseType: 'blob') — downloading it as-is produces
 *    a corrupt .xlsx/.pdf with no explanation. This detects that case and throws
 *    a real Error with the server's message instead.
 * 2. Reads the filename from Content-Disposition when the server sends one, instead
 *    of always trusting a client-guessed name.
 * 3. Calls URL.revokeObjectURL() after triggering the download — the old code
 *    never released the object URL it created.
 */
export async function downloadBlobResponse(
  response: HttpResponse<Blob>,
  fallbackFilename: string
): Promise<void> {
  const blob = response.body;
  if (!blob) {
    throw new Error('La respuesta del servidor no incluyó ningún archivo.');
  }

  if (isJsonError(blob)) {
    const message = await extractJsonErrorMessage(blob);
    throw new Error(message ?? 'Ocurrió un error al generar el archivo.');
  }

  const filename = filenameFromContentDisposition(response.headers.get('Content-Disposition')) ?? fallbackFilename;
  triggerDownload(blob, filename);
}

function isJsonError(blob: Blob): boolean {
  return blob.type.includes('application/json') || blob.type.includes('text/plain');
}

async function extractJsonErrorMessage(blob: Blob): Promise<string | null> {
  try {
    const text = await blob.text();
    const parsed = JSON.parse(text);
    return parsed?.error ?? parsed?.message ?? text;
  } catch {
    return null;
  }
}

function filenameFromContentDisposition(header: string | null): string | null {
  if (!header) return null;
  // Matches both filename="x.xlsx" and the RFC 5987 filename*=UTF-8''x.xlsx form.
  const utf8Match = /filename\*=UTF-8''([^;]+)/i.exec(header);
  if (utf8Match) return decodeURIComponent(utf8Match[1]);

  const plainMatch = /filename="?([^";]+)"?/i.exec(header);
  return plainMatch ? plainMatch[1] : null;
}

function triggerDownload(blob: Blob, filename: string): void {
  const url = URL.createObjectURL(blob);
  const link = document.createElement('a');
  link.href = url;
  link.download = filename;
  document.body.appendChild(link);
  link.click();
  document.body.removeChild(link);
  URL.revokeObjectURL(url);
}
