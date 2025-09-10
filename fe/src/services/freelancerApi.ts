import { Freelancer, PaginatedFreelancerResponse } from "@/types/freelancer";

const BASE_API_URL = process.env.NEXT_PUBLIC_API_URL || "http://localhost:5228";

export async function getFreelancers(
  page = 1,
  view: "active" | "archived" = "active",
  searchQuery = ""
): Promise<PaginatedFreelancerResponse> {
  const isSearching = searchQuery.trim().length > 0;

  if (isSearching) {
    const url = `${BASE_API_URL}/freelancers/search?query=${encodeURIComponent(searchQuery.trim())}`;
    const res = await fetch(url);
    if (!res.ok) throw new Error("Search failed");

    const data: Freelancer[] = await res.json();

    return {
      data,
      page: 1,
      pageSize: data.length,
      totalCount: data.length,
      totalPages: 1,
    };
  }

  // Regular listing (active or archived)
  const endpoint = view === "archived" ? "/freelancers/archived" : "/freelancers";
  const params = new URLSearchParams({ page: page.toString() });
  const url = `${BASE_API_URL}${endpoint}?${params.toString()}`;

  const res = await fetch(url);
  if (!res.ok) throw new Error("Failed to fetch freelancers");

  return await res.json();
}
