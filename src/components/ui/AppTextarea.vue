<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(
  defineProps<{
    id: string
    label: string
    modelValue: string
    rows?: number
    placeholder?: string
    required?: boolean
    disabled?: boolean
    error?: string
    help?: string
  }>(),
  {
    rows: 4,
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
  <div class="app-textarea">
    <label class="app-textarea__label" :for="id">{{ label }}</label>
    <textarea
      :id="id"
      v-model="value"
      class="app-textarea__input"
      :rows="rows"
      :placeholder="placeholder"
      :required="required"
      :disabled="disabled"
      :aria-invalid="Boolean(error)"
      :aria-describedby="describedBy"
    ></textarea>
    <p v-if="help" :id="`${id}-help`" class="app-textarea__help">
      {{ help }}
    </p>
    <p v-if="error" :id="`${id}-error`" class="app-textarea__error" role="alert">
      {{ error }}
    </p>
  </div>
</template>

<style scoped>
.app-textarea {
  display: grid;
  gap: 8px;
}

.app-textarea__label {
  color: var(--color-text);
  font-weight: 700;
}

.app-textarea__input {
  width: 100%;
  padding: 12px 14px;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-control);
  background: var(--color-input-surface);
  color: var(--color-text);
  font: inherit;
  resize: vertical;
}

.app-textarea__input:focus-visible {
  border-color: var(--color-primary);
  outline: 2px solid var(--color-focus-ring);
  outline-offset: 2px;
}

.app-textarea__input[aria-invalid='true'] {
  border-color: var(--color-error-border);
}

.app-textarea__help,
.app-textarea__error {
  margin: 0;
  font-size: 0.9rem;
}

.app-textarea__help {
  color: var(--color-text-muted);
}

.app-textarea__error {
  color: var(--color-error);
  font-weight: 700;
}
</style>
