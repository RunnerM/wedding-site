import { createRouter, createWebHashHistory } from 'vue-router'
import AccommodationView from '../views/AccommodationView.vue'
import HomeView from '../views/HomeView.vue'
import MenuView from '../views/MenuView.vue'
import ProgramView from '../views/ProgramView.vue'
import RSVPView from '../views/RSVPView.vue'

const router = createRouter({
  history: createWebHashHistory(),
  routes: [
    {
      path: '/',
      name: 'home',
      component: HomeView,
    },
    {
      path: '/program',
      name: 'program',
      component: ProgramView,
    },
    {
      path: '/accommodation',
      name: 'accommodation',
      component: AccommodationView,
    },
    {
      path: '/menu',
      name: 'menu',
      component: MenuView,
    },
    {
      path: '/rsvp/:inviteCode?',
      name: 'rsvp',
      component: RSVPView,
      props: true,
    },
  ],
})

export default router
