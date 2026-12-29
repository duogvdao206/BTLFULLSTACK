<script setup>
const prop = defineProps(['propNumber']);
const emit = defineEmits(['capNhatNumber']);
function tangNumber(){
    const newValue = prop.propNumber + 1;
    emit('capNhatNumber',newValue,'updated');
}
</script>
<template>
    <div>
        <h1>Đây là component con</h1>
        <p>Dữ liệu của cha:{{ propNumber }}</p>
        <button @click="tangNumber()">Tăng number</button>
    </div>
</template>
<style scoped>

</style>