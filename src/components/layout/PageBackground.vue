<template>
  <div class="page-background" aria-hidden="true">
    <div class="page-background__top"></div>
    <div class="page-background__middle"></div>
    <div class="page-background__bottom"></div>
  </div>
</template>

<style scoped>
.page-background {
  position: relative;
  z-index: 0;
  grid-area: 1 / 1;
  display: grid;
  grid-template-rows: auto 1fr auto;
  pointer-events: none;
  opacity: 0.80;
}

.page-background__top,
.page-background__middle,
.page-background__bottom {
  width: 100%;
  background-position: center;
  background-size: 100% auto;
}

.page-background__top {
  aspect-ratio: 210.84196 / 131.00456;
  background-image: url('/top.svg');
  background-position: top center;
  background-repeat: no-repeat;
}

.page-background__middle {
  min-height: 0;
  background-image: url('/middle.svg');
  background-position: top center;
  background-repeat: repeat-y;
  background-size: calc(100% + 2px) auto;
}

.page-background__bottom {
  aspect-ratio: 210.84196 / 52.082027;
  background-image: url('/bottom.svg');
  background-position: bottom center;
  background-repeat: no-repeat;
}
</style>
