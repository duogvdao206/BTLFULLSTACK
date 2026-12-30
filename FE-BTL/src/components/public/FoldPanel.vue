<script setup>
// Nút thu gọn, bấm vào thì một khung kính xổ lên phía trên. Nội dung khung truyền vào bằng slot.
import '@/styles/liquid.css'

defineProps({
  label: { type: String, required: true },
  badge: { type: Number, default: 0 },
  width: { type: String, default: '260px' },
})
const open = defineModel('open', { type: Boolean, default: false })
</script>

<template>
  <div class="fold">
    <Transition name="unfold">
      <div v-if="open" class="panel liquid" :style="{ width }">
        <slot />
      </div>
    </Transition>

    <button type="button" class="toggle liquid" :aria-expanded="open" @click="open = !open">
      {{ label }}
      <b v-if="badge">{{ badge }}</b>
      <v-icon :icon="open ? 'mdi-chevron-down' : 'mdi-chevron-up'" size="18" />
    </button>
  </div>
</template>

<style scoped>
.fold { position: relative; font-family: 'Segoe UI', system-ui, sans-serif; }
.toggle {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 6px 14px;
  border-radius: 999px;
  font: inherit;
  font-size: 0.88rem;
  font-weight: 600;
  white-space: nowrap;
  cursor: pointer;
  --liquid-dim: 0.72;
}
.toggle b { min-width: 20px; border-radius: 999px; background: #fff8ec; color: #3d1c0e; font-size: 0.75rem; line-height: 20px; text-shadow: none; }

/* xổ lên phía trên nút, không đẩy các phần tử khác */
.panel {
  position: absolute;
  right: 0;
  bottom: calc(100% + 8px);
  max-width: 92vw;
  max-height: 50vh;
  overflow-y: auto;
  padding: 8px;
  border-radius: 18px;
  transform-origin: 100% 100%;
  --liquid-dim: 0.65;
}

.unfold-enter-active, .unfold-leave-active { transition: opacity 0.25s, scale 0.25s; }
.unfold-enter-from, .unfold-leave-to { opacity: 0; scale: 0.85; }
</style>
