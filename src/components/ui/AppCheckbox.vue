<script setup lang="ts">
import { computed } from 'vue'

const props = withDefaults(
  defineProps<{
    id: string
    label: string
    modelValue: boolean | string[]
    value?: string
    name?: string
    disabled?: boolean
  }>(),
  {
    disabled: false,
  },
)

const emit = defineEmits<{
  'update:modelValue': [value: boolean | string[]]
}>()

const selected = computed({
  get: () => {
    if (Array.isArray(props.modelValue)) {
      return props.value !== undefined && props.modelValue.includes(props.value)
    }
    return props.modelValue
  },
  set: (checked: boolean) => {
    if (Array.isArray(props.modelValue) && props.value !== undefined) {
      emit(
        'update:modelValue',
        checked
          ? [...props.modelValue, props.value]
          : props.modelValue.filter((item) => item !== props.value),
      )
      return
    }
    emit('update:modelValue', checked)
  },
})
</script>

<template>
  <label class="app-checkbox" :for="id">
    <input
      :id="id"
      v-model="selected"
      class="app-checkbox__input"
      type="checkbox"
      :name="name"
      :value="value"
      :disabled="disabled"
    />
    <span>{{ label }}</span>
  </label>
</template>

<style scoped>
.app-checkbox {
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

.app-checkbox__input {
  width: 18px;
  height: 18px;
  flex: 0 0 auto;
  accent-color: var(--color-primary);
}
</style>
