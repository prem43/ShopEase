"use client"

import Link from "next/link"
import Image from "next/image"
import useSWR from "swr"
import { Header } from "@/components/layout/header"
import { Footer } from "@/components/layout/footer"
import { Card, CardContent } from "@/components/ui/card"
import { Skeleton } from "@/components/ui/skeleton"
import { getCategories } from "@/lib/api"
import { ArrowRight } from "lucide-react"

export default function CategoriesPage() {
  const { data, isLoading } = useSWR("categories", async () => {
    const response = await getCategories()
    return response.data
  })

  const categories = data || []

  return (
    <div className="min-h-screen flex flex-col">
      <Header />
      <main className="flex-1 container mx-auto px-4 py-8">
        <div className="text-center mb-12">
          <h1 className="text-4xl font-bold mb-4">Shop by Category</h1>
          <p className="text-muted-foreground max-w-2xl mx-auto">
            Browse through our carefully curated categories to find exactly what you're looking for.
          </p>
        </div>

        {isLoading ? (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {Array.from({ length: 6 }).map((_, i) => (
              <Skeleton key={i} className="aspect-[4/3] rounded-xl" />
            ))}
          </div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {categories.map((category) => (
              <Link key={category.id} href={`/products?categoryId=${category.id}`}>
                <Card className="group overflow-hidden border-0 shadow-md hover:shadow-xl transition-all duration-300">
                  <div className="relative aspect-[4/3] overflow-hidden">
                    <Image
                      src={category.imageUrl || `/placeholder.svg?height=300&width=400&query=${category.name} products`}
                      alt={category.name}
                      fill
                      className="object-cover group-hover:scale-105 transition-transform duration-500"
                    />
                    <div className="absolute inset-0 bg-gradient-to-t from-foreground/80 via-foreground/20 to-transparent" />
                    <CardContent className="absolute bottom-0 left-0 right-0 p-6 text-background">
                      <h3 className="text-2xl font-bold mb-1">{category.name}</h3>
                      <p className="text-background/80 text-sm mb-3">{category.description}</p>
                      <div className="flex items-center justify-between">
                        <span className="text-sm">{category.productCount} Products</span>
                        <span className="flex items-center text-sm group-hover:translate-x-1 transition-transform">
                          Shop Now <ArrowRight className="h-4 w-4 ml-1" />
                        </span>
                      </div>
                    </CardContent>
                  </div>
                </Card>
              </Link>
            ))}
          </div>
        )}
      </main>
      <Footer />
    </div>
  )
}
