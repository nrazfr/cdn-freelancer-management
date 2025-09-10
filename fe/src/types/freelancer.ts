export interface Freelancer {
  id: number;
  name: string;
  username: string;
  email: string;
  phoneNumber: string;
  isArchived: boolean;
  skillsets: string[];
  hobbies: string[];
}

export interface PaginatedFreelancerResponse {
  data: Freelancer[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}
