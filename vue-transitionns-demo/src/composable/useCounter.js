import {ref, computed} from 'vue'

export function useCounter(){
    const count = ref(0)

    const doubleCount = computed (()=>count.value *2 )

    function increment(){
        return count.value++
    }
    function decrement(){
        return count.value--
    }

    return{
        count,
        doubleCount,
        increment,
        decrement
    }
}