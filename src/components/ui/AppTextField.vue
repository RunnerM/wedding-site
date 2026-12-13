<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(
  defineProps<{
    id: string
    label: string
    modelValue: string
    type?: 'text' | 'email' | 'tel' | 'url'
    autocomplete?: string
    placeholder?: string
    required?: boolean
    disabled?: boolean
    error?: string
    help?: string
  }>(),
  {
    type: 'text',
    required: false,
    disabled: false,
    error: '',
    help: '',
  },
)

const emit = defineEmits<{
  'update:modelValue': [value: string]
}>()

const value = computed({
  get: () => props.modelValue,
  set: (nextValue: string) => emit('update:modelValue', nextValue),
})

const describedBy = computed(() => {
  const ids = []
  if (props.help) {
    ids.push(`${props.id}-help`)
  }
  if (props.error) {
    ids.push(`${props.id}-error`)
  }
  return ids.length ? ids.join(' ') : undefined
})
</script>

<template>
  <div class="app-text-field">
    <label class="app-text-field__label" :for="id">{{ label }}</label>
    <input
      :id="id"
      v-model="value"
      class="app-text-field__input"
      :type="type"
      :autocomplete="autocomplete"
      :placeholder="placeholder"
      :required="required"
      :disabled="disabled"
      :aria-invalid="Boolean(error)"
      :aria-describedby="describedBy"
    />
    <p v-if="help" :id="`${id}-help`" class="app-text-field__help">
      {{ help }}
    </p>
    <p v-if="error" :id="`${id}-error`" class="app-text-field__error" role="alert">
      {{ error }}
    </p>
  </div>
</template>

<style scoped>
.app-text-field {
  display: grid;
  gap: 8px;
}

.app-text-field__label {
  color: var(--color-text);
  font-weight: 700;
}

.app-text-field__input {
  width: 100%;
  padding: 12px 14px;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-control);
  background: var(--color-input-surface);
  color: var(--color-text);
  font: inherit;
}

.app-text-field__input:focus-visible {
  border-color: var(--color-primary);
  outline: 2px solid var(--color-focus-ring);
  outline-offset: 2px;
}

.app-text-field__input[aria-invalid='true'] {
  border-color: var(--color-error-border);
}

.app-text-field__help,
.app-text-field__error {
  margin: 0;
  font-size: 0.9rem;
}

.app-text-field__help {
  color: var(--color-text-muted);
}

.app-text-field__error {
  color: var(--color-error);
  font-weight: 700;
}
</style>
