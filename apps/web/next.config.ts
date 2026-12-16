import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  // Self-contained server build: what Aspire and the Docker image run in production.
  output: "standalone",
  cacheComponents: true,
  partialPrefetching: true,
  // The workspace package is TypeScript source; let Next.js compile it.
  transpilePackages: ["@tahaqaq/api-client"],
  turbopack: {
    rules: {
      "*.css": {
        loaders: ["@tailwindcss/turbopack"],
        as: "*.css",
      },
    },
  },
  // Arabic is the default language: the bare address opens the Arabic site.
  async redirects() {
    return [{ source: "/", destination: "/ar", permanent: false }];
  },
};

export default nextConfig;
