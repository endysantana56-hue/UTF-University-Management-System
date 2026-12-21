import { globalIgnores } from 'eslint/config'
import { defineConfigWithVueTs, vueTsConfigs } from '@vue/eslint-config-typescript'
import pluginVue from 'eslint-plugin-vue'
import pluginOxlint from 'eslint-plugin-oxlint'
import skipFormatting from 'eslint-config-prettier/flat'

// Combina las reglas de Vue, TypeScript, Oxlint y formato de Prettier.
export default defineConfigWithVueTs(
  {
    // Limita el análisis a componentes Vue y archivos TypeScript.
    name: 'app/files-to-lint',
    files: ['**/*.{vue,ts,mts,tsx}'],
  },

  // Excluye artefactos generados que no deben revisarse.
  globalIgnores(['**/dist/**', '**/dist-ssr/**', '**/coverage/**']),

  // Aplica reglas esenciales de Vue y recomendaciones de TypeScript.
  ...pluginVue.configs['flat/essential'],
  vueTsConfigs.recommended,

  // Integra las reglas configuradas por Oxlint.
  ...pluginOxlint.buildFromOxlintConfigFile('.oxlintrc.json'),

  // Evita conflictos entre ESLint y el formato administrado por Prettier.
  skipFormatting,
)
