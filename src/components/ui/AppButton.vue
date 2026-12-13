<script setup lang="ts">
import { computed } from 'vue'
import { RouterLink } from 'vue-router'

type ButtonVariant = 'primary' | 'secondary' | 'text'

const props = withDefaults(
  defineProps<{
    to?: string
    href?: string
    variant?: ButtonVariant
    type?: 'button' | 'submit' | 'reset'
    disabled?: boolean
    download?: string
    target?: string
    rel?: string
    ariaLabel?: string
    fullWidth?: boolean
  }>(),
  {
    variant: 'secondary',
    type: 'button',
    disabled: false,
    fullWidth: false,
  },
)

const buttonClasses = computed(() => [
  'app-button',
  `app-button--${props.variant}`,
  { 'app-button--full-width': props.fullWidth },
])
</script>

<template>
  <RouterLink
    v-if="to"
    :to="to"
    :class="buttonClasses"
    :aria-label="ariaLabel"
  >
    <slot />
  </RouterLink>

  <a
    v-else-if="href"
    :href="href"
    :class="buttonClasses"
    :download="download"
    :target="target"
    :rel="rel"
    :aria-label="ariaLabel"
  >
    <slot />
  </a>

  <button
    v-else
    :type="type"
    :class="buttonClasses"
    :disabled="disabled"
    :aria-label="ariaLabel"
  >
    <slot />
  </button>
</template>

<style scoped>
.app-button {
  display: inline-flex;
  min-height: 44px;
  align-items: center;
  justify-content: center;
  padding: 12px 20px;
  border: 1px solid var(--color-primary-soft-border);
  border-radius: 999px;
  background: var(--color-button-surface);
  color: var(--color-primary);
  font: inherit;
  font-weight: 800;
  text-decoration: none;
  cursor: pointer;
  box-shadow: var(--shadow-button);
  transition:
    box-shadow 180ms ease,
    transform 180ms ease,
    background 180ms ease;
}

.app-button:hover,
.app-button:focus-visible {
  transform: translateY(-1px);
}

.app-button:focus-visible {
  outline: 2px solid transparent;
  box-shadow:
    0 0 0 3px var(--color-focus-ring),
    var(--shadow-button);
}

.app-button--primary {
  border-color: var(--color-primary-border);
  background: var(--gradient-primary);
  color: var(--color-on-primary);
}

.app-button--text {
  min-height: auto;
  align-self: flex-start;
  padding: 0;
  border: 0;
  background: transparent;
  color: var(--color-primary);
  box-shadow: none;
}

.app-button--full-width {
  width: 100%;
}

.app-button:disabled {
  cursor: not-allowed;
  opacity: 0.58;
  transform: none;
}
</style>
