<script setup>
// Chọn lượng đá bằng thanh trượt. Mỗi nấc là 1 mức trong ICE_LEVELS (data/menu.js).
import { computed } from 'vue'
import FoldPanel from '@/components/public/FoldPanel.vue'
import { ICE_LEVELS } from '@/data/menu'

const ice = defineModel({ type: String, required: true })
const open = defineModel('open', { type: Boolean, default: false })

// thanh trượt làm việc với số thứ tự, bên ngoài dùng tên mức
const step = computed({
  get: () => ICE_LEVELS.indexOf(ice.value),
  set: (i) => (ice.value = ICE_LEVELS[i]),
})
</script>

<template>
  <FoldPanel v-model:open="open" :label="ice" width="270px">
    <p>Lượng đá: <strong>{{ ice }}</strong></p>
    <div class="slider">
      <v-slider
        v-model="step"
        :min="0"
        :max="ICE_LEVELS.length - 1"
        :step="1"
        show-ticks="always"
        tick-size="5"
        color="#fff8ec"
        track-color="#fff8ec"
        hide-details
        aria-label="Lượng đá"
      />
      <div class="levels">
        <button
          v-for="(level, i) in ICE_LEVELS"
          :key="level"
          type="button"
          :class="{ active: step === i }"
          @click="step = i"
        >{{ level }}</button>
      </div>
    </div>
  </FoldPanel>
</template>

<style scoped>
p { margin: 4px 8px 0; font-size: 0.85rem; }
.slider { padding: 0 16px 4px; }
/* chữ dưới thanh trượt: tâm mỗi chữ nằm đúng dưới nấc của nó */
.levels { display: flex; justify-content: space-between; margin: -4px -16px 0; }
.levels button { width: 56px; border: 0; background: none; color: inherit; font: inherit; font-size: 0.72rem; white-space: nowrap; opacity: 0.75; cursor: pointer; }
.levels button.active { opacity: 1; font-weight: 700; }
</style>
