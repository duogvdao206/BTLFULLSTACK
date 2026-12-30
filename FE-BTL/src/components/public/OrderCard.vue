<script setup>
// Khung chi tiết ở góc dưới trang chủ: chọn cỡ, số lượng, xem giá, đặt hàng
import { computed, ref, shallowRef, watch } from 'vue'
import DrinkCup from '@/components/public/DrinkCup.vue'
import { useNotifyStore } from '@/stores/notify'
import { formatMoney } from '@/utils'

const props = defineProps({
  flavor: { type: Object, required: true },
  price: { type: Number, required: true }, // giá cỡ M
})

const sizes = [
  { name: 'M', extra: 0 },
  { name: 'L', extra: 6000 },
]

const notify = useNotifyStore()
const size = shallowRef(sizes[0])
const quantity = ref(1)
const total = computed(() => (props.price + size.value.extra) * quantity.value)

// đổi vị thì số lượng về 1
watch(() => props.flavor.id, () => (quantity.value = 1))

function order() {
  // TODO: gửi đơn lên BE khi làm chức năng đặt hàng
  notify.error('Chức năng đặt hàng đang được làm, đơn chưa được gửi.')
}
</script>

<template>
  <div class="card">
    <div class="sizes">
      <button
        v-for="s in sizes"
        :key="s.name"
        type="button"
        :class="{ active: size === s }"
        :aria-pressed="size === s"
        @click="size = s"
      >
        <strong>{{ s.name }}</strong>
        <small>Cỡ</small>
      </button>
    </div>

    <div class="cup">
      <DrinkCup :drink="flavor.drink" :topping="flavor.topping" :pearl="flavor.pearl" :image="flavor.cup" />
    </div>

    <div class="detail">
      <Transition name="rise" mode="out-in">
        <div :key="flavor.id">
          <strong class="name">{{ flavor.name }}</strong>
          <p>{{ flavor.description }}</p>
        </div>
      </Transition>

      <div class="actions">
        <div class="quantity">
          <button type="button" aria-label="Bớt" :disabled="quantity <= 1" @click="quantity--">−</button>
          <span>{{ quantity }}</span>
          <button type="button" aria-label="Thêm" :disabled="quantity >= 20" @click="quantity++">+</button>
        </div>
        <button type="button" class="order" @click="order">
          <span>Đặt hàng</span>
          <span>{{ formatMoney(total) }}</span>
        </button>
      </div>
    </div>
  </div>
</template>

<style scoped>
.card {
  display: flex;
  gap: 12px;
  width: min(460px, 100%);
  padding: 12px;
  border-radius: 24px;
  background: rgba(40, 18, 8, 0.5); /* đủ tối để đọc chữ trên ảnh sáng */
  border: 1px solid rgba(255, 255, 255, 0.22);
  backdrop-filter: blur(14px) saturate(160%);
  -webkit-backdrop-filter: blur(14px) saturate(160%);
  box-shadow: inset 0 1px 1px rgba(255, 255, 255, 0.45), 0 10px 30px rgba(0, 0, 0, 0.25);
}
button { font: inherit; color: inherit; cursor: pointer; border: 0; }
button:disabled { opacity: 0.4; cursor: default; }

.sizes { display: flex; flex-direction: column; gap: 8px; }
.sizes button {
  flex: 1;
  width: 52px;
  border-radius: 14px;
  background: rgba(255, 255, 255, 0.14);
  line-height: 1.1;
  transition: background 0.3s, color 0.3s;
}
.sizes button.active { background: #fff8ec; color: #3d1c0e; }
.sizes strong { display: block; font-size: 1.3rem; }

.cup {
  display: flex;
  align-items: center;
  width: 70px;
  padding: 6px;
  border-radius: 14px;
  background: rgba(255, 255, 255, 0.14);
}

.detail { flex: 1; display: flex; flex-direction: column; justify-content: space-between; min-width: 0; }
.name { font-size: 1.15rem; }
p { font-family: sans-serif; font-size: 0.8rem; min-height: 2.6em; line-height: 1.3; margin-bottom: 6px; }

.actions { display: flex; align-items: center; gap: 8px; }
.quantity { display: flex; align-items: center; gap: 6px; }
.quantity button { width: 28px; height: 28px; border-radius: 50%; background: rgba(255, 255, 255, 0.18); }
.quantity span { min-width: 18px; text-align: center; }
.order {
  flex: 1;
  display: flex;
  justify-content: space-between;
  gap: 8px;
  padding: 6px 14px;
  border-radius: 999px;
  background: #fff8ec;
  color: #3d1c0e;
  white-space: nowrap;
  transition: transform 0.2s;
}
.order:hover { transform: translateY(-2px); }

.rise-enter-active, .rise-leave-active { transition: 0.25s; }
.rise-enter-from, .rise-leave-to { transform: translateY(16px); opacity: 0; }

@media (max-width: 420px) {
  .cup { display: none; }
}
</style>
