<script setup lang="ts">
import AppTextField from '../ui/AppTextField.vue'
import RSVPAllergyFields from './RSVPAllergyFields.vue'

withDefaults(
  defineProps<{
    idPrefix: string
    nameLabel: string
    personLabel: string
    name: string
    nameError?: string
    selectedAllergies: string[]
    otherAllergy: string
    showAllergy?: boolean
  }>(),
  {
    nameError: '',
    showAllergy: true,
  },
)

const emit = defineEmits<{
  'update:name': [value: string]
  'update:selectedAllergies': [value: string[]]
  'update:otherAllergy': [value: string]
}>()

function updateName(value: string) {
  emit('update:name', value)
}

function updateAllergies(value: string[]) {
  emit('update:selectedAllergies', value)
}

function updateOther(value: string) {
  emit('update:otherAllergy', value)
}
</script>

<template>
  <div class="rsvp-person-fields">
    <AppTextField
      :id="`${idPrefix}-name`"
      :label="nameLabel"
      :model-value="name"
      :error="nameError"
      autocomplete="name"
      required
      @update:model-value="updateName"
    />

    <RSVPAllergyFields
      v-if="showAllergy"
      :person-label="personLabel"
      :id-prefix="idPrefix"
      :selected-allergies="selectedAllergies"
      :other-allergy="otherAllergy"
      @update:selected-allergies="updateAllergies"
      @update:other-allergy="updateOther"
    />
  </div>
</template>

<style scoped>
.rsvp-person-fields {
  display: grid;
  gap: 18px;
}
</style>
