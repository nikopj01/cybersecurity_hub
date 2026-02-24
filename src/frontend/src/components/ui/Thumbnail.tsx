type ThumbnailProps = {
  src?: string;
  alt: string;
  className?: string;
  fallbackLabel?: string;
  fit?: "cover" | "contain";
};

export function Thumbnail({ src, alt, className = "", fallbackLabel = "No image", fit = "cover" }: ThumbnailProps) {
  if (src && src.trim().length > 0) {
    return <img src={src} alt={alt} className={`${fit === "cover" ? "object-cover" : "object-contain"} ${className}`} loading="lazy" />;
  }

  return (
    <div
      className={`grid place-items-center rounded-md border border-white/10 bg-slate-900 text-slate-400 ${className}`}
      aria-label={fallbackLabel}
    >
      <div className="flex flex-col items-center">
        <svg width="24" height="24" viewBox="0 0 24 24" fill="none" aria-hidden="true">
          <path d="M12 3 5 6v5c0 4.4 2.8 8.4 7 9.7 4.2-1.3 7-5.3 7-9.7V6l-7-3Z" stroke="currentColor" strokeWidth="1.5" />
          <path d="m9.5 12 1.8 1.8 3.2-3.4" stroke="currentColor" strokeWidth="1.5" />
        </svg>
        <span className="mt-1 text-[10px] uppercase tracking-[0.12em]">{fallbackLabel}</span>
      </div>
    </div>
  );
}
