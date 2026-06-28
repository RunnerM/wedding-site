export const siteConfig = {
  brandMark: 'A & B',
  coupleNames: 'Anna & Balazs',
  weddingDate: '14 September 2026',
  heroTitle: 'We are getting married',
  introText:
    'Join us for a relaxed celebration with the people we love most. This site gathers the schedule, travel notes, accommodation details, and dinner menu in one place.',
  footerText: 'With love, Anna & Balazs',
  navigation: [
    { label: 'Home', path: '/' },
    { label: 'Program', path: '/program' },
    { label: 'Accommodation', path: '/accommodation' },
    { label: 'Menu', path: '/menu' },
  ],
  homeHighlights: [
    {
      title: 'Ceremony and dinner',
      text: 'The ceremony, reception, and dinner are planned at the same venue so the day stays simple for everyone.',
    },
    {
      title: 'Everything in one place',
      text: 'Use the pages below to check the timeline, find your accommodation, open maps, and download room assignments.',
    },
    {
      title: 'Static and easy to update',
      text: 'All visible text is configured in one file, so details can be changed without touching page components.',
    },
  ],
  program: {
    title: 'Wedding program',
    intro:
      'A calm timeline for the day. Exact times can be adjusted later in the config file.',
    timeline: [
      {
        time: '15:00',
        title: 'Guest arrival',
        location: 'Garden entrance',
        description:
          'Welcome drinks and a little time to settle in before the ceremony begins.',
      },
      {
        time: '16:00',
        title: 'Ceremony',
        location: 'Outdoor ceremony space',
        description:
          'The main ceremony with close family and friends gathered together.',
      },
      {
        time: '17:00',
        title: 'Photos and reception',
        location: 'Terrace',
        description:
          'Group photos, congratulations, and light refreshments before dinner.',
      },
      {
        time: '19:00',
        title: 'Dinner',
        location: 'Main hall',
        description:
          'A shared dinner with one fixed guest menu served for everyone.',
      },
      {
        time: '21:00',
        title: 'Party',
        location: 'Main hall',
        description:
          'Music, dancing, and late evening snacks until the celebration winds down.',
      },
    ],
  },
  accommodation: {
    title: 'Accommodation',
    intro:
      'Suggested places to stay near the venue. Each option includes a map link and practical navigation notes.',
    roomAssignmentsDownload: {
      label: 'Download room assignments',
      fileName: 'room-assignments.txt',
      href: './downloads/room-assignments.txt',
    },
    options: [
      {
        name: 'Lakeside Guest House',
        address: 'Example Lake Road 12, Wedding Town',
        travelTime: '5 minutes by car from the venue',
        mapsUrl: 'https://www.google.com/maps/search/?api=1&query=Example+Lake+Road+12+Wedding+Town',
        navigation:
          'Best for guests who prefer the closest option. Parking is available in front of the guest house.',
        notes: 'Breakfast included. Check-in starts from 14:00.',
      },
      {
        name: 'Old Town Hotel',
        address: 'Main Square 4, Wedding Town',
        travelTime: '12 minutes by car from the venue',
        mapsUrl: 'https://www.google.com/maps/search/?api=1&query=Main+Square+4+Wedding+Town',
        navigation:
          'Recommended for guests arriving by public transport. Taxi pickup is easiest from the main square.',
        notes: 'Central location with restaurants and cafes nearby.',
      },
      {
        name: 'Garden Apartments',
        address: 'Rose Street 8, Wedding Town',
        travelTime: '8 minutes by car from the venue',
        mapsUrl: 'https://www.google.com/maps/search/?api=1&query=Rose+Street+8+Wedding+Town',
        navigation:
          'A good option for families or small groups. Use the courtyard entrance after 20:00.',
        notes: 'Apartments include small kitchens and shared parking.',
      },
    ],
  },
  menu: {
    title: 'Dinner menu',
    intro:
      'The wedding dinner has one fixed guest menu. Please let the couple know about allergies separately.',
    optionName: 'Celebration menu',
    courses: [
      {
        course: 'Starter',
        items: ['Seasonal cream soup with herb croutons'],
      },
      {
        course: 'Main course',
        items: ['Roasted chicken breast with garden vegetables and potato gratin'],
      },
      {
        course: 'Dessert',
        items: ['Wedding cake and fruit plate'],
      },
      {
        course: 'Drinks',
        items: ['Still and sparkling water', 'House wine', 'Coffee and tea'],
      },
    ],
  },
} as const
