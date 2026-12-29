<script setup>
/**
 * Trang CRUD dùng chung: bảng + tìm kiếm + phân trang + form thêm/sửa + xóa.
 * Slot "form": các ô nhập, nhận { item }.
 * Slot "item.<key>": tùy biến cách hiển thị 1 cột.
 */
import { computed, ref, watch } from 'vue'
import { errorMessage } from '@/api/http'
import { useAuthStore } from '@/stores/auth'
import { useNotifyStore } from '@/stores/notify'

const props = defineProps({
  title: { type: String, required: true },
  store: { type: Object, required: true },
  headers: { type: Array, required: true },
  defaultItem: { type: Function, required: true }, // trả về object rỗng cho form thêm mới
  toForm: { type: Function, default: (item) => ({ ...item }) },
  maxWidth: { type: [Number, String], default: 500 },
})

const auth = useAuthStore()
const notify = useNotifyStore()
const canEdit = computed(() => auth.can('catalog.manage'))

const columns = computed(() =>
  canEdit.value
    ? [...props.headers, { title: 'Thao tác', key: 'actions', align: 'end' }]
    : props.headers,
)

const search = ref('')
const page = ref(1)
const pageSize = ref(10)
const dialog = ref(false)
const saving = ref(false)
const editingId = ref(null)
const form = ref({})
const formRef = ref(null)

async function load() {
  try {
    await props.store.fetch({ page: page.value, pageSize: pageSize.value, search: search.value })
  } catch (error) {
    notify.error(errorMessage(error))
  }
}

watch(search, () => {
  if (page.value === 1) load()
  else page.value = 1
})
watch([page, pageSize], load)
load()

function openForm(item) {
  editingId.value = item?.id ?? null
  form.value = item ? props.toForm(item) : props.defaultItem()
  dialog.value = true
}

async function save() {
  const { valid } = await formRef.value.validate()
  if (!valid) return
  saving.value = true
  try {
    await props.store.save(form.value, editingId.value)
    dialog.value = false
    notify.success('Đã lưu')
  } catch (error) {
    notify.error(errorMessage(error))
  } finally {
    saving.value = false
  }
}

async function remove(item) {
  if (!confirm(`Bạn có chắc muốn xóa "${item.name}"?`)) return
  try {
    await props.store.remove(item.id)
    // xóa dòng cuối của trang thì lùi 1 trang
    if (!props.store.items.length && page.value > 1) page.value--
    notify.success('Đã xóa')
  } catch (error) {
    notify.error(errorMessage(error))
  }
}
</script>

<template>
  <div class="d-flex flex-wrap align-center ga-4 mb-4">
    <h2>{{ title }}</h2>
    <v-spacer />
    <v-text-field
      v-model="search"
      placeholder="Tìm kiếm..."
      prepend-inner-icon="mdi-magnify"
      hide-details
      clearable
      max-width="320"
      min-width="220"
    />
    <v-btn v-if="canEdit" color="primary" prepend-icon="mdi-plus" @click="openForm()">Thêm</v-btn>
  </div>

  <v-card>
    <v-data-table-server
      v-model:page="page"
      v-model:items-per-page="pageSize"
      :headers="columns"
      :items="store.items"
      :items-length="store.total"
      :loading="store.loading"
      :items-per-page-options="[10, 25, 50]"
      disable-sort
    >
      <!-- Chuyển tiếp slot item.<key> từ trang cha xuống bảng -->
      <template v-for="(_, name) in $slots" :key="name" #[name]="slotProps">
        <slot v-if="name.startsWith('item.')" :name="name" v-bind="slotProps" />
      </template>

      <template #item.actions="{ item }">
        <v-btn icon="mdi-pencil" variant="text" size="small" title="Sửa" @click="openForm(item)" />
        <v-btn icon="mdi-delete" variant="text" size="small" color="error" title="Xóa" @click="remove(item)" />
      </template>
    </v-data-table-server>
  </v-card>

  <v-dialog v-model="dialog" :max-width="maxWidth">
    <v-card :title="editingId ? 'Cập nhật' : 'Thêm mới'">
      <v-form ref="formRef" @submit.prevent="save">
        <v-card-text>
          <slot name="form" :item="form" />
        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn @click="dialog = false">Hủy</v-btn>
          <v-btn type="submit" color="primary" variant="flat" :loading="saving">Lưu</v-btn>
        </v-card-actions>
      </v-form>
    </v-card>
  </v-dialog>
</template>
