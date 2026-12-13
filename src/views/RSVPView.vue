<script setup lang="ts">
import { computed, reactive, ref, watch } from 'vue'
import RSVPAllergyFields from './RSVPAllergyFields.vue'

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
  <section class="page-heading rsvp-page-heading">
    <p class="eyebrow">RSVP</p>
    <h1>Válasz az esküvői meghívóra</h1>
    <p class="lead">
      Kérjük, jelezze részvételi szándékát, és ossza meg velünk a szükséges
      részleteket.
    </p>
    <p v-if="props.inviteCode" class="rsvp-invite-code">
      Meghívó azonosító: {{ props.inviteCode }}
    </p>
  </section>

  <section v-if="!submitted" class="rsvp-card">
    <form class="rsvp-form" novalidate @submit.prevent="handleSubmit">
      <fieldset class="rsvp-fieldset">
        <legend>Részt vesz az esküvőn?</legend>
        <div class="rsvp-choice-grid">
          <label class="rsvp-choice">
            <input
              v-model="attendance"
              type="radio"
              name="attendance"
              value="attending"
              required
            />
            <span>Igen, részt veszek</span>
          </label>
          <label class="rsvp-choice">
            <input
              v-model="attendance"
              type="radio"
              name="attendance"
              value="not-attending"
              required
            />
            <span>Nem tudok részt venni</span>
          </label>
        </div>
        <p v-if="errors.attendance" class="rsvp-error" role="alert">
          {{ errors.attendance }}
        </p>
      </fieldset>

      <div class="rsvp-field">
        <label class="rsvp-label" for="guest-name">Név</label>
        <input
          id="guest-name"
          v-model="guestName"
          class="rsvp-input"
          type="text"
          autocomplete="name"
          required
          :aria-invalid="Boolean(errors.guestName)"
          :aria-describedby="errors.guestName ? 'guest-name-error' : undefined"
        />
        <p v-if="errors.guestName" id="guest-name-error" class="rsvp-error" role="alert">
          {{ errors.guestName }}
        </p>
      </div>

      <template v-if="isAttending">
        <RSVPAllergyFields
          person-label="Első vendég"
          id-prefix="guest"
          :selected-allergies="guestAllergies"
          :other-allergy="guestOtherAllergy"
          @update:selected-allergies="guestAllergies = $event"
          @update:other-allergy="guestOtherAllergy = $event"
        />

        <section v-if="allowExtraPeople" class="rsvp-extra-section">
          <div class="rsvp-section-heading">
            <h2>További vendégek</h2>
            <p>Adja hozzá azokat a személyeket, akik Önnel együtt érkeznek.</p>
          </div>

          <div
            v-for="person in extraPeople"
            :key="person.id"
            class="rsvp-extra-person"
          >
            <div class="rsvp-field">
              <label class="rsvp-label" :for="`extra-person-${person.id}`">
                Vendég neve
              </label>
              <input
                :id="`extra-person-${person.id}`"
                v-model="person.name"
                class="rsvp-input"
                type="text"
                autocomplete="name"
                required
                :aria-invalid="Boolean(errors.extraPeople[person.id])"
                :aria-describedby="
                  errors.extraPeople[person.id]
                    ? `extra-person-error-${person.id}`
                    : undefined
                "
              />
              <p
                v-if="errors.extraPeople[person.id]"
                :id="`extra-person-error-${person.id}`"
                class="rsvp-error"
                role="alert"
              >
                {{ errors.extraPeople[person.id] }}
              </p>
            </div>
            <button
              class="button rsvp-remove-button"
              type="button"
              @click="removeExtraPerson(person.id)"
            >
              Eltávolítás
            </button>

            <RSVPAllergyFields
              class="rsvp-extra-person-allergies"
              :person-label="person.name.trim() || 'További vendég'"
              :id-prefix="`extra-person-${person.id}`"
              :selected-allergies="person.selectedAllergies"
              :other-allergy="person.otherAllergy"
              @update:selected-allergies="person.selectedAllergies = $event"
              @update:other-allergy="person.otherAllergy = $event"
            />
          </div>

          <button
            class="button rsvp-add-button"
            type="button"
            @click="addExtraPerson"
          >
            További vendég hozzáadása
          </button>
        </section>

      </template>

      <div class="rsvp-field">
        <label class="rsvp-label" for="rsvp-note">Üzenet</label>
        <textarea
          id="rsvp-note"
          v-model="note"
          class="rsvp-input rsvp-textarea"
          rows="4"
          placeholder="Egyéb megjegyzés vagy különleges kérés"
        ></textarea>
      </div>

      <button class="button primary rsvp-submit" type="submit">
        Válasz elküldése
      </button>
    </form>
  </section>

  <section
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
    <button class="button" type="button" @click="editResponse">
      Válasz szerkesztése
    </button>
  </section>
</template>
