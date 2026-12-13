<script setup lang="ts">
import { computed } from 'vue'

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
</script>

<template>
  <fieldset class="rsvp-fieldset rsvp-person-allergies">
    <legend>Étkezési allergia – {{ personLabel }}</legend>
    <p class="rsvp-field-help">
      Jelölje be az összes olyan lehetőséget, amely releváns.
    </p>
    <div class="rsvp-checkbox-grid">
      <label
        v-for="option in allergyOptions"
        :key="option.value"
        class="rsvp-checkbox"
      >
        <input
          v-model="selected"
          type="checkbox"
          :value="option.value"
        />
        <span>{{ option.label }}</span>
      </label>
    </div>

    <div v-if="selected.includes('other')" class="rsvp-field rsvp-other-allergy">
      <label class="rsvp-label" :for="`${idPrefix}-other-allergy`">
        Egyéb allergia részletei
      </label>
      <input
        :id="`${idPrefix}-other-allergy`"
        v-model="other"
        class="rsvp-input"
        type="text"
      />
    </div>
  </fieldset>
</template>
