import {createStore} from 'vuex'

const store = createStore({
    //1.state
    state: {
        students:[
            {id: 1, name: 'why', age: 18},
            {id: 2, name: 'kobe', age: 24},
            {id: 3, name: 'james', age: 30},
        ]
    },
    //2.Getters
    getters: {
        getAllStudents(state){
            return state.students
        },
        getStudentCount(state){
            return state.students.length
        }
    },
    //3.Mutations
    mutations: {
        ADD_STUDENT(state, student){
            state.students.push(student)
        },
        DELETE_STUDENT(state, id){
            state.students = state.students.filter((item) => item.id !== id)
        }
    },
    //4.Actions
    actions: {
        addStudentAction(context, student){
            context.commit('ADD_STUDENT', student)
        },
        deleteStudentAction(context, id){
            context.commit('DELETE_STUDENT', id)
        }
    }
})
export default store