export function Logo({
  size = "md",
  showText = true,
  light = false,
}: {
  size?: "sm" | "md" | "lg";
  showText?: boolean;
  light?: boolean;
}) {
  const iconSizes = {
    sm: "h-8 w-8",
    md: "h-9 w-9",
    lg: "h-11 w-11",
  };

  return (
    <div className="inline-flex items-center gap-2.5 select-none">
      <svg
        viewBox="0 0 40 40"
        fill="none"
        xmlns="http://www.w3.org/2000/svg"
        className={`${iconSizes[size]} shrink-0 drop-shadow-xs`}
        aria-hidden="true"
      >
        <defs>
          <linearGradient id="rmGrad" x1="0" y1="0" x2="40" y2="40" gradientUnits="userSpaceOnUse">
            <stop offset="0%" stopColor="#4F46E5" />
            <stop offset="100%" stopColor="#7C3AED" />
          </linearGradient>
        </defs>
        <rect width="40" height="40" rx="10" fill="url(#rmGrad)" />
        <path
          d="M12 28V12H20.5C23.5376 12 26 14.2386 26 17C26 19.35 24.21 21.32 21.8 21.85L26.5 28H22.2L18 22.2H15.5V28H12ZM15.5 19.2H20.2C21.5807 19.2 22.5 18.25 22.5 17C22.5 15.75 21.5807 14.8 20.2 14.8H15.5V19.2Z"
          fill="white"
        />
        <circle cx="29.5" cy="11.5" r="2.5" fill="#A5B4FC" />
      </svg>

      {showText && (
        <span
          className={`text-lg font-bold tracking-tight ${
            light ? "text-white" : "text-slate-900"
          }`}
        >
          Recruit<span className={light ? "text-indigo-200" : "text-indigo-600"}>Mind</span>
        </span>
      )}
    </div>
  );
}
