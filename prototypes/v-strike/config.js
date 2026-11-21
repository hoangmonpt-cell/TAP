// PROTOTYPE - NOT FOR PRODUCTION
// Question: Cam giac ngam ban goc nhin thu nhat FPS ket hop ky nang khoi luot va co che dat go bom chien thuat tren web 3D co du cuon hut va muot ma khong?
// Date: 2026-11-21
// Every tuning value lives here, each with value, min, max and step. The game reads them live
// through tune.<name> (index.html); the tweak panel, an add-on, writes them back here.
window.CONFIG = {
  seed: 1,
  volume: { value: 0.6, min: 0, max: 1, step: 0.05 },
  mouseSensitivity: { value: 0.0022, min: 0.0005, max: 0.01, step: 0.0001 },
  playerSpeed: { value: 7.0, min: 3, max: 14, step: 0.5 },
  playerWalkSpeed: { value: 3.8, min: 2, max: 8, step: 0.2 },
  dashSpeed: { value: 24.0, min: 10, max: 40, step: 1.0 },
  dashDuration: { value: 0.22, min: 0.1, max: 0.5, step: 0.02 },
  dashCooldown: { value: 8.0, min: 2, max: 20, step: 1.0 },
  smokeDuration: { value: 12.0, min: 4, max: 25, step: 1.0 },
  smokeRadius: { value: 4.5, min: 2, max: 8, step: 0.5 },
  rifleDamageHead: { value: 150, min: 80, max: 200, step: 5 },
  rifleDamageBody: { value: 36, min: 20, max: 60, step: 2 },
  rifleDamageLegs: { value: 28, min: 15, max: 45, step: 1 },
  rifleFireRate: { value: 0.105, min: 0.05, max: 0.3, step: 0.01 }, // seconds between shots (approx 9.5 rps)
  rifleSpreadStand: { value: 0.003, min: 0.0005, max: 0.02, step: 0.0005 },
  rifleSpreadMove: { value: 0.065, min: 0.02, max: 0.15, step: 0.005 },
  rifleMagSize: { value: 25, min: 10, max: 40, step: 1 },
  rifleReloadTime: { value: 2.2, min: 1.0, max: 4.0, step: 0.1 },
  botHp: { value: 100, min: 50, max: 150, step: 10 },
  botArmor: { value: 50, min: 0, max: 50, step: 10 },
  botSpeed: { value: 5.0, min: 2, max: 10, step: 0.5 },
  botReactionTime: { value: 0.32, min: 0.1, max: 0.8, step: 0.05 },
  botAccuracy: { value: 0.75, min: 0.3, max: 0.95, step: 0.05 },
  spikePlantTime: { value: 4.0, min: 2.0, max: 7.0, step: 0.5 },
  spikeDefuseTime: { value: 7.0, min: 3.0, max: 10.0, step: 0.5 },
  spikeDetonateTime: { value: 45.0, min: 20.0, max: 60.0, step: 1.0 }
};
