import type { Config } from 'tailwindcss';

export default {
  content: ['../Default.aspx', './src/*.ts'],
  theme: {
    extend: {
      // Vrednosti po temama su u src/_teme.scss.
      colors: {
        pozadina: 'var(--pozadina)',
        povrsina: 'var(--povrsina)',
        tekst: 'var(--tekst)',
        ivica: 'var(--ivica)',
        okvir: 'var(--okvir)',
        zleb: 'var(--zleb)',
        dugme: 'var(--dugme)',
        'dugme-tekst': 'var(--dugme-tekst)',
        fokus: 'var(--fokus)',
        greska: 'var(--greska)',
      },
      fontFamily: {
        sans: ['"Segoe UI"', 'system-ui', 'sans-serif'],
      },
      screens: {
        // Telefon polozen: tabla levo, komande desno.
        polozen: { raw: '(orientation: landscape) and (max-height: 560px)' },
      },
    },
  },
} satisfies Config;
