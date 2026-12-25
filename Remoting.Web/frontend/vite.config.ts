import { fileURLToPath } from 'node:url';
import autoprefixer from 'autoprefixer';
import tailwindcss from 'tailwindcss';
import { defineConfig } from 'vite';

const putanja = (relativna: string): string => fileURLToPath(new URL(relativna, import.meta.url));

export default defineConfig({
  publicDir: false,
  css: {
    postcss: { plugins: [tailwindcss(), autoprefixer()] },
  },
  build: {
    // Remoting.Web/dist, odakle fajlove koristi Default.aspx.
    outDir: '../dist',
    emptyOutDir: true,
    target: 'es2020',
    minify: false,
    modulePreload: false,
    rollupOptions: {
      input: {
        igra: putanja('./src/igra.ts'),
        tema: putanja('./src/tema.ts'),
      },
      output: {
        entryFileNames: '[name].js',
        assetFileNames: '[name][extname]',
      },
    },
  },
});
