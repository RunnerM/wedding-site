<script setup lang="ts">
import { computed } from 'vue'
import AppCheckbox from '../ui/AppCheckbox.vue'
import AppTextField from '../ui/AppTextField.vue'

const props = defineProps<{
  personLabel: string
  idPrefix: string
  selectedAllergies: string[]
  otherAllergy: string
}>()

const emit = defineEmits<{
  'update:selectedAllergies': [value: string[]]
  'update:otherAllergy': [value: string]
}>()

const allergyOptions = [
  { value: 'gluten', label: 'Glutén' },
  { value: 'dairy', label: 'Tejtermék' },
  { value: 'nuts', label: 'Diófélék' },
  { value: 'eggs', label: 'Tojás' },
  { value: 'soy', label: 'Szója' },
  { value: 'other', label: 'Egyéb' },
] as const

const selected = computed({
  get: () => props.selectedAllergies,
  set: (value: string[]) => emit('update:selectedAllergies', value),
})

const other = computed({
  get: () => props.otherAllergy,
  set: (value: string) => emit('update:otherAllergy', value),
})

function updateSelected(value: boolean | string[]) {
  if (Array.isArray(value)) {
    emit('update:selectedAllergies', value)
  }
}
</script>

<template>
  <fieldset class="rsvp-allergy-fields">
    <legend>Étkezési allergia – {{ personLabel }}</legend>
    <p class="rsvp-allergy-fields__help">
      Jelölje be az összes olyan lehetőséget, amely releváns.
    </p>
    <div class="rsvp-allergy-fields__options">
      <AppCheckbox
        v-for="option in allergyOptions"
        :id="`${idPrefix}-allergy-${option.value}`"
        :key="option.value"
        :label="option.label"
        :model-value="selected"
        :value="option.value"
        @update:model-value="updateSelected"
      />
    </div>

    <AppTextField
      v-if="selected.includes('other')"
      :id="`${idPrefix}-other-allergy`"
      v-model="other"
      class="rsvp-allergy-fields__other"
      label="Egyéb allergia részletei"
    />
  </fieldset>
</template>

<style scoped>
.rsvp-allergy-fields {
  display: grid;
  gap: 12px;
  margin: 0;
  padding: 18px;
  border: 1px solid var(--color-border);
  border-radius: var(--radius-control);
  background: var(--color-card-soft);
}

.rsvp-allergy-fields legend {
  color: var(--color-text);
  font-family: var(--font-heading);
  font-size: 1.35rem;
  font-weight: 500;
}

.rsvp-allergy-fields__help {
  margin: 0;
  color: var(--color-text-muted);
}

.rsvp-allergy-fields__options {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 12px;
}

.rsvp-allergy-fields__other {
  margin-top: 12px;
}

@media (max-width: 520px) {
  .rsvp-allergy-fields__options {
    grid-template-columns: 1fr;
  }
}
</style>
