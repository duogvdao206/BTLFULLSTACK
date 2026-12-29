<template>
    <div>
        <h2>Counter component</h2>
        <p>Giá trị count: {{ count }}</p>
        <button @click="count++">Tăng count</button>
    </div>
</template>
<script setup>
    import { ref,
    onBeforeMount,
    onMounted,
    onBeforeUpdate,
    onUpdated,
    onBeforeUnmount,
    onUnmounted
    } from 'vue'
    const count = ref(0)
    //1. Trước khi component được gắn vào DOM
    onBeforeMount(()=> {
        console.log("1. onBeforeMount")
    })
    //2. Sau khi component được gắn vào DOM
    onMounted(()=> {
        console.log("2. onMounted")
    })
    //3. Trước khi DOM được cập nhật
    onBeforeUpdate(()=> {
        console.log("3. onBeforeUpdate")
    })
    //4. Sau khi DOM được cập nhật
    onUpdated(()=> {
        console.log("4. onUpdated")
    })
    //5. Trước khi component bị hủy
    onBeforeUnmount(()=> {
        console.log("5. onBeforeUnmount")
    })
    //6. Sau khi component bị hủy
    onUnmounted(()=> {
        console.log("6. onUnmounted")
    })
</script>