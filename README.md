# Wedding Site

A static Vue wedding website built with Vite. The site has separate pages for the main welcome text, program timeline, accommodation options, and dinner menu.

## Edit content

Most visible text and structured page content lives in:

```txt
src\config\siteConfig.ts
```

Update that file to change names, dates, intro text, navigation labels, timeline items, accommodation entries, Google Maps links, room assignment download metadata, and menu courses.

## Room assignments download

The accommodation page links to:

```txt
public\downloads\room-assignments.txt
```

Replace that placeholder with the final file, or update `roomAssignmentsDownload` in `src\config\siteConfig.ts` to point at a different static file.

## Local development

```sh
npm install
npm run dev
```

## Static build

```sh
npm run build
```

The static output is generated in `dist`. It can be hosted on GitHub Pages or any static file host.

This project uses hash-based routing and a relative Vite base path so it works when published under a GitHub Pages project path.

This template should help get you started developing with Vue 3 and TypeScript in Vite. The template uses Vue 3 `<script setup>` SFCs, check out the [script setup docs](https://v3.vuejs.org/api/sfc-script-setup.html#sfc-script-setup) to learn more.

Learn more about the recommended Project Setup and IDE Support in the [Vue Docs TypeScript Guide](https://vuejs.org/guide/typescript/overview.html#project-setup).
