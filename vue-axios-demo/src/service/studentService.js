import axios from "axios";
const API_URL = "https://jsonplaceholder.typicode.com/users";

//  hàm lấy danh sách sinh viên
function getStudents() {
  return axios.get(API_URL);
}

// hàm lấy thông tin sinh viên theo id
function getStudentById(id) {
  return axios.get(`${API_URL}/${id}`);
}

// hàm thêm sinh viên mới
function addStudent(student) {
  return axios.post(API_URL, student);
}

// hàm sửa thông tin sinh viên theo id
function updateStudent(id, student) {
  return axios.put(`${API_URL}/${id}`, student);
}

// hàm xóa sinh viên theo id
function deleteStudent(id) {
  return axios.delete(`${API_URL}/${id}`);
}

export { getStudents,
         getStudentById, 
         addStudent, 
         updateStudent, 
         deleteStudent };