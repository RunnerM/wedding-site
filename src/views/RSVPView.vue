<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'
import RSVPPersonFields from '../components/rsvp/RSVPPersonFields.vue'
import AppButton from '../components/ui/AppButton.vue'
import AppCard from '../components/ui/AppCard.vue'
import AppRadioGroup from '../components/ui/AppRadioGroup.vue'
import AppTextarea from '../components/ui/AppTextarea.vue'
import PageHeading from '../components/content/PageHeading.vue'

type Attendance = 'attending' | 'not-attending' | ''

interface ExtraPerson {
  id: number
  name: string
  selectedAllergies: string[]
  otherAllergy: string
}

const props = defineProps<{
  inviteCode?: string
}>()

const allowExtraPeople = true
const attendance = ref<Attendance>('')
const guestName = ref('')
const extraPeople = ref<ExtraPerson[]>([])
const guestAllergies = ref<string[]>([])
const guestOtherAllergy = ref('')
const note = ref('')
const submitted = ref(false)
let nextExtraPersonId = 0

const attendanceOptions = [
  { value: 'attending', label: 'Igen, részt veszek' },
  { value: 'not-attending', label: 'Nem tudok részt venni' },
] as const

const errors = reactive({
  attendance: '',
  guestName: '',
  extraPeople: {} as Record<number, string>,
})

const isAttending = computed(() => attendance.value === 'attending')

watch(attendance, (value) => {
  if (value === 'not-attending') {
    extraPeople.value = []
    guestAllergies.value = []
    guestOtherAllergy.value = ''
  }
})

function addExtraPerson() {
  if (!allowExtraPeople) {
    return
  }

  extraPeople.value.push({
    id: nextExtraPersonId,
    name: '',
    selectedAllergies: [],
    otherAllergy: '',
  })
  nextExtraPersonId += 1
}

function removeExtraPerson(id: number) {
  extraPeople.value = extraPeople.value.filter((person) => person.id !== id)
  delete errors.extraPeople[id]
}

function validate() {
  let isValid = true
  errors.attendance = ''
  errors.guestName = ''
  errors.extraPeople = {}

  if (!attendance.value) {
    errors.attendance = 'Kérjük, válasszon egy lehetőséget.'
    isValid = false
  }

  if (!guestName.value.trim()) {
    errors.guestName = 'Kérjük, adja meg a nevét.'
    isValid = false
  }

  if (isAttending.value && allowExtraPeople) {
    extraPeople.value.forEach((person) => {
      if (!person.name.trim()) {
        errors.extraPeople[person.id] = 'Kérjük, adja meg a vendég nevét.'
        isValid = false
      }
    })
  }

  return isValid
}

function handleSubmit() {
  if (!validate()) {
    return
  }

  submitted.value = true
}

function editResponse() {
  submitted.value = false
}
</script>

<template>
  <PageHeading
    class="rsvp-page-heading"
    eyebrow="RSVP"
    title="Válasz az esküvői meghívóra"
    intro="Kérjük, jelezze részvételi szándékát, és ossza meg velünk a szükséges részleteket."
  >
    <p v-if="props.inviteCode" class="rsvp-invite-code">
      Meghívó azonosító: {{ props.inviteCode }}
    </p>
  </PageHeading>

  <AppCard v-if="!submitted" class="rsvp-card">
    <form class="rsvp-form" novalidate @submit.prevent="handleSubmit">
      <AppRadioGroup
        v-model="attendance"
        legend="Részt vesz az esküvőn?"
        name="attendance"
        :options="attendanceOptions"
        :error="errors.attendance"
        required
      />

      <RSVPPersonFields
        id-prefix="guest"
        name-label="Név"
        person-label="Első vendég"
        :name="guestName"
        :name-error="errors.guestName"
        :selected-allergies="guestAllergies"
        :other-allergy="guestOtherAllergy"
        :show-allergy="isAttending"
        @update:name="guestName = $event"
        @update:selected-allergies="guestAllergies = $event"
        @update:other-allergy="guestOtherAllergy = $event"
      />

      <section v-if="isAttending && allowExtraPeople" class="rsvp-extra-section">
        <div class="rsvp-section-heading">
          <h2>További vendégek</h2>
          <p>Adja hozzá azokat a személyeket, akik Önnel együtt érkeznek.</p>
        </div>

        <div
          v-for="person in extraPeople"
          :key="person.id"
          class="rsvp-extra-person"
        >
          <RSVPPersonFields
            :id-prefix="`extra-person-${person.id}`"
            name-label="Vendég neve"
            :person-label="person.name.trim() || 'További vendég'"
            :name="person.name"
            :name-error="errors.extraPeople[person.id]"
            :selected-allergies="person.selectedAllergies"
            :other-allergy="person.otherAllergy"
            @update:name="person.name = $event"
            @update:selected-allergies="person.selectedAllergies = $event"
            @update:other-allergy="person.otherAllergy = $event"
          />

          <AppButton
            class="rsvp-remove-button"
            variant="secondary"
            @click="removeExtraPerson(person.id)"
          >
            Eltávolítás
          </AppButton>
        </div>

        <AppButton
          class="rsvp-add-button"
          variant="secondary"
          @click="addExtraPerson"
        >
          További vendég hozzáadása
        </AppButton>
      </section>

      <AppTextarea
        id="rsvp-note"
        v-model="note"
        label="Üzenet"
        placeholder="Egyéb megjegyzés vagy különleges kérés"
      />

      <AppButton class="rsvp-submit" variant="primary" type="submit">
        Válasz elküldése
      </AppButton>
    </form>
  </AppCard>

  <AppCard
    v-else
    class="rsvp-card rsvp-confirmation"
    role="status"
    aria-live="polite"
  >
    <p class="eyebrow">Köszönjük</p>
    <h2>A válasz rögzítve lett ezen az oldalon.</h2>
    <p>
      Ez a jelenlegi verzió még nem küld adatot szerverre. A részleteket most
      még módosíthatja.
    </p>
    <AppButton @click="editResponse">Válasz szerkesztése</AppButton>
  </AppCard>
</template>

<style scoped>
.rsvp-page-heading {
  margin-bottom: 32px;
}

.rsvp-invite-code {
  margin: 18px 0 0;
  color: var(--color-primary);
  font-weight: 700;
}

.rsvp-card {
  max-width: 780px;
  margin: 0 auto;
  padding: 32px;
}

.rsvp-form {
  display: grid;
  gap: 28px;
}

.rsvp-extra-section {
  display: grid;
  gap: 18px;
  padding-top: 24px;
  border-top: 1px solid var(--color-border);
}

.rsvp-section-heading h2 {
  margin: 0 0 6px;
  color: var(--color-text);
  font-family: var(--font-heading);
  font-size: 1.35rem;
  font-weight: 500;
}

.rsvp-section-heading p {
  margin: 0;
  color: var(--color-text-muted);
}

.rsvp-extra-person {
  display: grid;
  grid-template-columns: minmax(0, 1fr) auto;
  gap: 12px;
  align-items: end;
}

.rsvp-remove-button,
.rsvp-add-button {
  min-height: 46px;
}

.rsvp-submit {
  width: fit-content;
}

.rsvp-confirmation {
  text-align: center;
}

.rsvp-confirmation .eyebrow {
  margin: 0 0 10px;
  color: var(--color-primary);
  font-size: 0.78rem;
  font-weight: 800;
  letter-spacing: 0.16em;
  text-transform: uppercase;
}

.rsvp-confirmation h2 {
  margin: 0 0 14px;
  color: var(--color-text);
  font-family: var(--font-heading);
  font-size: clamp(1.45rem, 3vw, 2rem);
  font-weight: 500;
  line-height: 1.08;
}

.rsvp-confirmation p {
  color: var(--color-text-muted);
}

.rsvp-confirmation :deep(.app-button) {
  margin-top: 16px;
}

@media (max-width: 520px) {
  .rsvp-card {
    padding: 22px;
    border-radius: 24px;
  }

  .rsvp-extra-person {
    grid-template-columns: 1fr;
  }

  .rsvp-remove-button,
  .rsvp-submit {
    width: 100%;
  }
}
</style>
