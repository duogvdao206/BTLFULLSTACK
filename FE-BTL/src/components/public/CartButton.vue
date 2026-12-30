<script setup>
// Nút giỏ hàng trên thanh top, bấm vào xổ ra danh sách món
import { ref } from 'vue'
import { TOPPING_IMAGES } from '@/data/menu'
import { MAX_QUANTITY, useCartStore } from '@/stores/cart'
import { useNotifyStore } from '@/stores/notify'
import { formatMoney } from '@/utils'
import { disintegrate } from '@/utils/disintegrate'
import '@/styles/liquid.css'

const cart = useCartStore()
const notify = useNotifyStore()
const list = ref(null)
const footer = ref(null)
const removing = new Set() // key các dòng đang tan, tránh bấm chồng

// bấm "−" khi còn 1 cốc: cho dòng tan hết rồi mới bỏ khỏi giỏ
async function decrease(line, event) {
  if (removing.has(line.key)) return
  if (line.quantity > 1) return cart.setQuantity(line, line.quantity - 1)

  removing.add(line.key)
  await disintegrate(event.currentTarget.closest('li'))
  cart.setQuantity(line, 0)
  removing.delete(line.key)
}

async function clearAll() {
  if (removing.size) return
  removing.add('all')
  await Promise.all([...list.value.children, footer.value].map((el) => disintegrate(el)))
  cart.clear()
  removing.clear()
}

function checkout() {
  // TODO: gửi đơn lên BE khi làm chức năng đặt hàng
  notify.error('Chức năng đặt hàng đang được làm, đơn chưa được gửi.')
}
</script>

<template>
  <v-menu :close-on-content-click="false" :offset="8" location="bottom end">
    <template #activator="{ props }">
      <button v-bind="props" type="button" class="cart-button liquid" :aria-label="`Giỏ hàng, ${cart.count} món`">
        <v-icon icon="mdi-cart-outline" size="18" />
        <span v-if="cart.count" :key="cart.count" class="badge">{{ cart.count }}</span>
      </button>
    </template>

    <div class="panel liquid">
      <strong class="title">Giỏ hàng</strong>

      <p v-if="!cart.items.length" class="empty">Chưa có món nào.</p>

      <template v-else>
        <ul ref="list">
          <li v-for="line in cart.items" :key="line.key">
            <div class="name">
              {{ line.name }}
              <small>Cỡ {{ line.size }}<template v-if="line.ice"> · {{ line.ice }}</template> · {{ formatMoney(line.price) }}</small>
              <small v-for="t in line.toppings" :key="t" class="extra">
                <img v-if="TOPPING_IMAGES[t]" :src="TOPPING_IMAGES[t]" alt="" />{{ t }}
              </small>
            </div>
            <div class="quantity">
              <button type="button" aria-label="Bớt" @click="decrease(line, $event)">−</button>
              <span>{{ line.quantity }}</span>
              <button
                type="button"
                aria-label="Thêm"
                :disabled="line.quantity >= MAX_QUANTITY"
                @click="cart.setQuantity(line, line.quantity + 1)"
              >+</button>
            </div>
          </li>
        </ul>

        <div ref="footer">
          <div class="total">
            <span>Tổng</span>
            <strong>{{ formatMoney(cart.total) }}</strong>
          </div>
          <button type="button" class="checkout" @click="checkout">Đặt hàng</button>
          <button type="button" class="clear" @click="clearAll">Xoá giỏ</button>
        </div>
      </template>
    </div>
  </v-menu>
</template>

<style scoped>
button { font: inherit; color: inherit; cursor: pointer; }
button:disabled { opacity: 0.4; cursor: default; }

.cart-button {
  position: relative;
  display: grid;
  place-items: center;
  width: 34px;
  height: 30px;
  border-radius: 999px;
  transition: transform 0.2s;
}
.cart-button:hover { transform: translateY(-2px); }
.badge {
  position: absolute;
  top: -6px;
  right: -6px;
  min-width: 17px;
  padding: 0 4px;
  border-radius: 999px;
  background: #e0453a;
  color: #fff;
  font-size: 0.68rem;
  line-height: 17px;
  animation: pop 0.35s ease-out;
}
@keyframes pop { 50% { scale: 1.45; } }

.panel {
  width: min(340px, 92vw);
  padding: 14px;
  border-radius: 20px;
  --liquid-dim: 0.72; /* khung có nhiều chữ: làm dịu nền phía sau một chút */
}
.title { font-size: 1rem; }
.empty { padding: 16px 0 4px; text-align: center; }
ul { max-height: 45vh; margin: 8px 0; padding: 0; overflow-y: auto; list-style: none; }
li { display: flex; align-items: center; gap: 10px; padding: 8px 0; border-bottom: 1px solid rgba(255, 255, 255, 0.18); }
.name { flex: 1; font-size: 0.9rem; }
.name small { display: block; opacity: 0.8; }
.name .extra { display: flex; align-items: center; gap: 6px; }
.extra img { width: 22px; height: 18px; object-fit: contain; }
.quantity { display: flex; align-items: center; gap: 8px; }
.quantity button { width: 26px; height: 26px; border: 0; border-radius: 50%; background: rgba(255, 255, 255, 0.2); }
.total { display: flex; justify-content: space-between; margin-bottom: 10px; font-size: 1.05rem; }
.checkout {
  width: 100%;
  padding: 8px;
  border: 0;
  border-radius: 999px;
  background: #fff8ec;
  color: #3d1c0e;
  font-weight: 600;
}
.clear { display: block; margin: 8px auto 0; border: 0; background: none; font-size: 0.8rem; opacity: 0.8; }
</style>
