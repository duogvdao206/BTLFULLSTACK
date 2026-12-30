<script setup>
// Phiếu nhỏ góc phải: đang chọn cỡ nào, đá mức nào, topping gì (kèm ảnh)
import { TOPPING_IMAGES } from '@/data/menu'
import { formatMoney } from '@/utils'
import '@/styles/liquid.css'

defineProps({
  name: { type: String, required: true }, // tên vị
  size: { type: String, required: true },
  ice: { type: String, required: true },
  toppings: { type: Array, default: () => [] }, // { id, name, price }
})
</script>

<template>
  <aside class="ticket liquid" aria-label="Phiếu chọn món">
    <strong>{{ name }} · {{ size }}</strong>

    <div class="row ice">
      <img src="/images/da-1.webp" alt="" :class="{ none: ice === 'Không đá' }" />
      <span>{{ ice }}</span>
    </div>

    <TransitionGroup name="item" tag="ul">
      <li v-for="t in toppings" :key="t.id" class="row">
        <!-- topping mới thêm mà chưa có ảnh thì hiện chữ cái đầu -->
        <img v-if="TOPPING_IMAGES[t.name]" :src="TOPPING_IMAGES[t.name]" alt="" />
        <b v-else>{{ t.name[0] }}</b>
        <span>{{ t.name }}</span>
        <small>+{{ formatMoney(t.price) }}</small>
      </li>
    </TransitionGroup>

    <small v-if="!toppings.length" class="empty">Chưa thêm topping</small>
  </aside>
</template>

<style scoped>
.ticket {
  width: 230px;
  padding: 10px 12px;
  border-radius: 18px;
  font-family: 'Segoe UI', system-ui, sans-serif;
  --liquid-dim: 0.72;
}
.ticket > strong { display: block; font-size: 0.9rem; }
ul { margin: 0; padding: 0; list-style: none; }
.row { display: flex; align-items: center; gap: 8px; padding: 1px 0; font-size: 0.8rem; }
.row span { flex: 1; }
.row img, .row b { width: 28px; height: 24px; object-fit: contain; }
.row b { display: grid; place-items: center; border-radius: 50%; background: rgba(255, 255, 255, 0.25); }
.ice { margin-top: 4px; border-top: 1px dashed rgba(255, 255, 255, 0.4); padding-top: 4px; }
.ice img.none { opacity: 0.25; filter: grayscale(1); }
.empty { display: block; padding-top: 2px; }

.item-enter-active, .item-leave-active { transition: opacity 0.3s, translate 0.3s; }
.item-enter-from, .item-leave-to { opacity: 0; translate: 24px 0; }
</style>
