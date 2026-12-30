import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import { flavors } from '@/data/flavors'

/** Vị đang chọn ở trang chủ. Các trang khách khác lấy màu nền theo vị này. */
export const useFlavorStore = defineStore('flavor', () => {
  const index = ref(0)
  const current = computed(() => flavors[index.value])
  const background = computed(
    () => `radial-gradient(circle at 50% 45%, ${current.value.background[0]}, ${current.value.background[1]})`,
  )

  function select(i) {
    index.value = (i + flavors.length) % flavors.length
  }

  return { index, current, background, select }
})
