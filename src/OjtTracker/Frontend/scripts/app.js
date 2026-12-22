import { animate } from "motion";

const still = matchMedia("(prefers-reduced-motion: reduce)");
const play = (...args) => still.matches || animate(...args);

window.ojt = {
  // A time lands on the card like a bundy-clock stamp.
  stamp: (el) =>
    play(el, { scale: [2, 0.94, 1], rotate: [-14, -3], opacity: [0, 1] }, { duration: 0.45, ease: "easeOut" }),

  // The dial swells once at the top of every hour.
  hour: (el) => play(el, { scale: [1, 1.07, 1] }, { duration: 1.2, ease: "easeInOut" }),

  // The progress bar grows to its value.
  grow: (el) => play(el, { scaleX: [0, 1] }, { duration: 0.9, ease: [0.22, 1, 0.36, 1] }),

  back: () => history.back(),
};
