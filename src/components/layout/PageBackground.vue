<template>
  <div class="page-background" aria-hidden="true">
    <div class="page-background__top"></div>
    <div class="page-background__middle"></div>
    <div class="page-background__bottom"></div>
  </div>
</template>

<style scoped>
.page-background {
  position: absolute;
  inset: 0;
  z-index: 0;
  display: grid;
  grid-template-rows: auto 1fr auto;
  pointer-events: none;
  opacity: 0.46;
}

.page-background__top,
.page-background__middle,
.page-background__bottom {
  width: 100%;
  background-position: center;
  background-size: 100% auto;
}

.page-background__top {
  aspect-ratio: 216.01323 / 200;
  background-image: url('/background.svg#svgView(viewBox(0,0,216.01323,200))');
  background-position: top center;
  background-repeat: no-repeat;
}

.page-background__middle {
  min-height: 0;
  background-image: url('/background.svg#svgView(viewBox(0,200,216.01323,40))');
  background-position: top center;
  background-repeat: repeat-y;
}

.page-background__bottom {
  aspect-ratio: 216.01323 / 60;
  background-image: url('/background.svg#svgView(viewBox(0,240,216.01323,60))');
  background-position: bottom center;
  background-repeat: no-repeat;
}
</style>
