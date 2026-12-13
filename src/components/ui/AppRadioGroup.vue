<script setup lang="ts">
import { computed } from 'vue'

interface RadioOption {
  value: string
  label: string
}

const props = withDefaults(
  defineProps<{
    legend: string
    name: string
    options: readonly RadioOption[]
    modelValue: string
    required?: boolean
    error?: string
  }>(),
  {
    required: false,
    error: '',
  },
)

const emit = defineEmits<{
  'update:modelValue': [value: string]
}>()

const selected = computed({
  get: () => props.modelValue,
  set: (value: string) => emit('update:modelValue', value),
})
</script>

<template>
  <fieldset
    class="app-radio-group"
    :aria-invalid="Boolean(error)"
    :aria-describedby="error ? `${name}-error` : undefined"
  >
    <legend>{{ legend }}</legend>
    <div class="app-radio-group__options">
      <label
        v-for="option in options"
        :key="option.value"
        class="app-radio-group__option"
        :for="`${name}-${option.value}`"
      >
        <input
          :id="`${name}-${option.value}`"
          v-model="selected"
          type="radio"
          :name="name"
          :value="option.value"
          :required="required"
        />
        <span>{{ option.label }}</span>
      </label>
    </div>
    <p v-if="error" :id="`${name}-error`" class="app-radio-group__error" role="alert">
      {{ error }}
    </p>
  </fieldset>
</template>

<style scoped>
.app-radio-group {
  display: grid;
  gap: 12px;
  margin: 0;
  padding: 0;
  border: 0;
}

.app-radio-group legend {
  color: var(--color-text);
  font-family: var(--font-heading);
  font-size: 1.35rem;
  font-weight: 500;
}

.app-radio-group__options {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 12px;
}

.app-radio-group__option {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 14px 16px;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-control);
  background: var(--color-control-surface);
  color: var(--color-text);
  cursor: pointer;
}

.app-radio-group__option input {
  width: 18px;
  height: 18px;
  flex: 0 0 auto;
  accent-color: var(--color-primary);
}

.app-radio-group__error {
  margin: 0;
  color: var(--color-error);
  font-size: 0.9rem;
  font-weight: 700;
}

@media (max-width: 520px) {
  .app-radio-group__options {
    grid-template-columns: 1fr;
  }
}
</style>
