export const siteConfig = {
  brandMark: 'R & M',
  coupleNames: 'Rebeka & Matyi',
  weddingDate: '2026. augusztus 8.',
  heroTitle: 'Házasságot kötünk',
  introText:
    'Csatlakozzon hozzánk egy nyugodt ünneplésre a legkedvesebb embereinkkel. Ez az oldal összegyűjti a programot, utazási információkat, szálláslehetőségeket és a vacsora menüt egy helyen.',
  footerText: 'Szeretettel, Rebeka & Matyi',
  navigation: [
    { label: 'Főoldal', path: '/' },
    { label: 'Program', path: '/program' },
    { label: 'Szállás', path: '/accommodation' },
    { label: 'Menü', path: '/menu' },
  ],
  homeHighlights: [
    {
      title: 'Ceremónia és vacsora',
      text: 'A ceremónia, a fogadás és a vacsora ugyanazon a helyszínen kerül megrendezésre, így a nap mindenki számára egyszerű marad.',
    },
    {
      title: 'Minden egy helyen',
      text: 'Használja az alábbi oldalakat az ütemterv ellenőrzéséhez, a szállás megtalálásához, a térképek megnyitásához és a szobabeosztások letöltéséhez.',
    },
    {
      title: 'Statikus és könnyen frissíthető',
      text: 'Az összes látható szöveg egy fájlban van konfigurálva, így a részletek módosíthatók az oldal komponenseinek érintése nélkül.',
    },
  ],
  program: {
    title: 'Esküvői program',
    intro:
      'A nap nyugodt ütemterve. A pontos időpontok később a konfigurációs fájlban módosíthatók.',
    timeline: [
      {
        time: '15:00',
        title: 'Vendég érkezés',
        location: 'Kert bejárat',
        description:
          'Vendégek érkezése, üdvözlő italok, rövid ismerkedés a helyszínnel. A vendégeknek lehetőségük lesz a helyszínt felfedezni, és kényelmesen elhelyezkedni a ceremónia előtt.',
      },
      {
        time: '16:00',
        title: 'Ceremónia',
        location: 'Kültéri ceremónia helyszín',
        description:
          'A fő ceremónia, ahol a közeli család és barátok gyűlnek össze.',
      },
      {
        time: '17:00',
        title: 'Fotózás és fogadás',
        location: 'Terasz',
        description:
          'Csoportképek, gratulációk és könnyű frissítők vacsora előtt.',
      },
      {
        time: '19:00',
        title: 'Vacsora',
        location: 'Főterem',
        description:
          'Közös vacsora egy fix vendégmenüvel mindenki számára.',
      },
      {
        time: '21:00',
        title: 'Buli',
        location: 'Főterem',
        description:
          'Zene, tánc és késő esti harapnivalók, amíg a mulatság véget nem ér.',
      },
    ],
  },
  accommodation: {
    title: 'Szállás',
    intro:
      'Javasolt szálláshelyek a helyszín közelében. Minden lehetőség tartalmaz térképes linket és gyakorlati navigációs megjegyzéseket.',
    roomAssignmentsDownload: {
      label: 'Szobabeosztás letöltése',
      fileName: 'room-assignments.txt',
      href: './downloads/room-assignments.txt',
    },
    options: [
      {
        name: 'Lakeside Guest House',
        address: 'Example Lake Road 12, Wedding Town',
        travelTime: '5 perc autóval a helyszíntől',
        mapsUrl: 'https://www.google.com/maps/search/?api=1&query=Example+Lake+Road+12+Wedding+Town',
        navigation:
          'Leginkább azoknak ajánlott, akik a legközelebbi lehetőséget preferálják. Parkolás a vendégház előtt lehetséges.',
        notes: 'Reggeli benne van. Bejelentkezés 14:00-tól.',
      },
      {
        name: 'Old Town Hotel',
        address: 'Main Square 4, Wedding Town',
        travelTime: '12 perc autóval a helyszíntől',
        mapsUrl: 'https://www.google.com/maps/search/?api=1&query=Main+Square+4+Wedding+Town',
        navigation:
          'Ajánlott azoknak, akik tömegközlekedéssel érkeznek. A taxi felvétel a főtérről a legegyszerűbb.',
        notes: 'Központi elhelyezkedés éttermekkel és kávézókkal a közelben.',
      },
      {
        name: 'Garden Apartments',
        address: 'Rose Street 8, Wedding Town',
        travelTime: '8 perc autóval a helyszíntől',
        mapsUrl: 'https://www.google.com/maps/search/?api=1&query=Rose+Street+8+Wedding+Town',
        navigation:
          'Ajánlott családoknak vagy kis csoportoknak. Használja a belső udvari bejáratot 20:00 után.',
        notes: 'Az apartmanok kis konyhával és közös parkolóval rendelkeznek.',
      },
    ],
  },
  menu: {
    title: 'Vacsora menü',
    intro:
      'A vacsora egy fix vendégmenüvel rendelkezik. Kérjük, jelezze az ifjú párnak az esetleges allergiákat külön.',
    optionName: 'Ünnepi menü',
    courses: [
      {
        course: 'Előétel',
        items: ['Szezonális krémleves gyógynövényes krutonnal'],
      },
      {
        course: 'Főétel',
        items: ['Sült csirkemell kertész zöldségekkel és burgonya gratinnal'],
      },
      {
        course: 'Desszert',
        items: ['Esküvői torta és gyümölcstál'],
      },
      {
        course: 'Italok',
        items: ['Szénsavmentes és szénsavas víz', 'Ház bora', 'Kávé és tea'],
      },
    ],
  },
} as const
