import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class AppUserService {
  private readonly API_URL = 'http://localhost:5000/api/AppUsers';

constructor(private http: HttpClient) { }

getAllUsers() {
  return this.http.get(`${this.API_URL}`);
}

getUserById(id: number) {
  return this.http.get(`${this.API_URL}/${id}`);
}

createUser(user: any) {
  return this.http.post(`${this.API_URL}`, user);
}

updateUser(id: number, user: any) {
  return this.http.put(`${this.API_URL}/${id}`, user);
}

deleteUser(id: number) {
  return this.http.delete(`${this.API_URL}/${id}`);
}



}
